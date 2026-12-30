using Hamoola.Data;
using Hamoola.Models;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.Services;

/// <summary>قواعد السوق: العروض، القبول، والرحلات. كل تغيير حالة بيمرق من هون.</summary>
public class MarketService(AppDbContext db)
{
    const string Changed = "صار تحديث على الحمولة هلأ، حدّث الصفحة وجرّب مرة ثانية.";

    /// <summary>الحمولات اللي بيشوفها السائقين: مفتوحة، موعدها ما راح، وشركتها موثّقة.</summary>
    public IQueryable<Load> OpenLoads()
    {
        var today = Clock.Today;
        return db.Loads.Where(l => l.Status == LoadStatus.Open && l.LoadDate >= today && l.Company.Status == VerificationStatus.Approved);
    }

    public void Notify(int userId, string text, string? link = null) =>
        db.Notifications.Add(new Notification { UserId = userId, Text = text, Link = link, CreatedAt = DateTime.UtcNow });

    public async Task<Result> PlaceBid(int driverId, int loadId, decimal amount, string? note)
    {
        if (amount is <= 0 or > 20000) return Result.Fail("اكتب سعر بين 1 و 20,000 دينار.");
        if (note?.Length > 120) return Result.Fail("الملاحظة أطول من 120 حرف.");

        // إذا سائقين قدّموا بنفس اللحظة، بنعيد المحاولة بدل ما نرفض
        for (var attempt = 0; attempt < 3; attempt++)
        {
            db.ChangeTracker.Clear();
            var driver = await db.Drivers.Include(d => d.User).Include(d => d.Truck).SingleOrDefaultAsync(d => d.UserId == driverId);
            if (driver is null) return Result.Fail("الحساب مش موجود.");
            if (driver.Status != VerificationStatus.Approved) return Result.Fail("بتقدر تقدّم سعر بعد ما نوثّق حسابك.");

            var load = await OpenLoads().SingleOrDefaultAsync(l => l.Id == loadId);
            if (load is null) return Result.Fail("الحمولة ما عادت متاحة.");
            if (load.Tons > driver.Truck.MaxTons) return Result.Fail("وزن الحمولة أعلى من حمولة شاحنتك.");

            var bid = await db.Bids.SingleOrDefaultAsync(b => b.LoadId == loadId && b.DriverId == driverId);
            if (bid?.Status == BidStatus.Rejected) return Result.Fail("التاجر رفض عرضك على هاي الحمولة.");

            var isNew = bid is null || bid.Status == BidStatus.Withdrawn;
            if (bid is null) db.Bids.Add(bid = new Bid { LoadId = loadId, DriverId = driverId });
            bid.Amount = amount;
            bid.Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            bid.Status = BidStatus.Pending;
            if (isNew) bid.CreatedAt = DateTime.UtcNow;

            // تحديث الحمولة بيخلّي RowVersion يكشف إذا انقبل عرض ثاني بنفس اللحظة
            load.UpdatedAt = DateTime.UtcNow;
            Notify(load.CompanyId, $"{driver.User.FullName} {(isNew ? "قدّم" : "عدّل")} عرض {amount.Money()} على {load.FromCity} إلى {load.ToCity}", $"/Company/Load/{loadId}");

            try { await db.SaveChangesAsync(); return Result.Success; }
            catch (DbUpdateException) when (attempt < 2) { }
            catch (DbUpdateException) { return Result.Fail(Changed); }
        }
        return Result.Fail(Changed);
    }

    public async Task<Result> WithdrawBid(int driverId, int bidId)
    {
        var bid = await db.Bids.SingleOrDefaultAsync(b => b.Id == bidId && b.DriverId == driverId);
        if (bid is null) return Result.Fail("العرض مش موجود.");
        if (bid.Status != BidStatus.Pending) return Result.Fail("ما بتقدر تسحب العرض بعد ما ردّ التاجر.");
        bid.Status = BidStatus.Withdrawn;
        return await Save();
    }

    /// <summary>التاجر بيقبل عرض: بينحجز السائق، بتنرفض باقي العروض، وبتنعمل الرحلة. كله أو ولا إشي.</summary>
    public async Task<Result> AcceptBid(int companyId, int bidId)
    {
        var bid = await db.Bids.Include(b => b.Driver).Include(b => b.Load).ThenInclude(l => l.Bids)
            .SingleOrDefaultAsync(b => b.Id == bidId && b.Load.CompanyId == companyId);
        if (bid is null) return Result.Fail("العرض مش موجود.");
        var load = bid.Load;
        if (load.Status != LoadStatus.Open) return Result.Fail("الحمولة ما عادت بتستقبل عروض.");
        if (load.LoadDate < Clock.Today) return Result.Fail("موعد التحميل راح. الغيها ونزّلها بموعد جديد.");
        if (bid.Status != BidStatus.Pending) return Result.Fail("العرض انسحب أو تغيّر.");
        if (bid.Driver.Status != VerificationStatus.Approved) return Result.Fail("حساب السائق مش موثّق حالياً.");

        load.Status = LoadStatus.Assigned;
        load.UpdatedAt = DateTime.UtcNow;
        bid.Status = BidStatus.Accepted;
        db.Trips.Add(new Trip { LoadId = load.Id, DriverId = bid.DriverId, Price = bid.Amount, Stage = TripStage.Booked, CreatedAt = DateTime.UtcNow });
        Notify(bid.DriverId, $"انقبل عرضك: {load.FromCity} إلى {load.ToCity} بـ {bid.Amount.Money()}", "/Driver/Bids");

        foreach (var other in load.Bids.Where(b => b.Id != bid.Id && b.Status == BidStatus.Pending))
        {
            other.Status = BidStatus.Rejected;
            Notify(other.DriverId, $"التاجر اختار عرض ثاني: {load.FromCity} إلى {load.ToCity}", "/Driver/Bids");
        }
        return await Save(); // SaveChanges وحدة = Transaction وحدة
    }

    public async Task<Result> CancelLoad(int companyId, int loadId)
    {
        var load = await db.Loads.Include(l => l.Bids).SingleOrDefaultAsync(l => l.Id == loadId && l.CompanyId == companyId);
        if (load is null) return Result.Fail("الحمولة مش موجودة.");
        if (load.Status != LoadStatus.Open) return Result.Fail("ما بتقدر تلغي حمولة انحجزت مع سائق.");
        load.Status = LoadStatus.Cancelled;
        load.UpdatedAt = DateTime.UtcNow;
        foreach (var b in load.Bids.Where(b => b.Status == BidStatus.Pending))
        {
            b.Status = BidStatus.Rejected;
            Notify(b.DriverId, $"انلغت الحمولة: {load.FromCity} إلى {load.ToCity}", "/Driver/Bids");
        }
        return await Save();
    }

    public async Task<Result> StartTrip(int driverId, int tripId)
    {
        var trip = await db.Trips.Include(t => t.Load).SingleOrDefaultAsync(t => t.Id == tripId && t.DriverId == driverId);
        if (trip is null) return Result.Fail("الرحلة مش موجودة.");
        if (trip.Stage != TripStage.Booked) return Result.Fail("الرحلة بلّشت من قبل.");
        if (await db.Trips.AnyAsync(t => t.DriverId == driverId && t.Stage >= TripStage.HeadingToPickup && t.Stage <= TripStage.AtBorder))
            return Result.Fail("خلّص رحلتك الحالية أول.");
        trip.Stage = TripStage.HeadingToPickup;
        Notify(trip.Load.CompanyId, $"السائق بالطريق يحمّل: {trip.Load.FromCity} إلى {trip.Load.ToCity}", $"/Company/Load/{trip.LoadId}");
        return await Save();
    }

    public static TripStage Next(TripStage stage, Load load) => stage switch
    {
        TripStage.HeadingToPickup => TripStage.Loaded,
        TripStage.Loaded => load.BorderCrossing is null ? TripStage.Delivered : TripStage.AtBorder,
        TripStage.AtBorder => TripStage.Delivered,
        _ => throw new InvalidOperationException("ما في مرحلة بعدها.")
    };

    /// <param name="from">المرحلة اللي كانت ظاهرة للسائق، عشان الكبسة المزدوجة ما تقفز مرحلتين.</param>
    public async Task<Result> AdvanceTrip(int driverId, int tripId, TripStage from)
    {
        var trip = await db.Trips.Include(t => t.Load).SingleOrDefaultAsync(t => t.Id == tripId && t.DriverId == driverId);
        if (trip is null) return Result.Fail("الرحلة مش موجودة.");
        if (trip.Stage != from || trip.Stage is TripStage.Booked or TripStage.Delivered) return Result.Fail("حالة الرحلة تحدّثت من قبل.");

        trip.Stage = Next(trip.Stage, trip.Load);
        if (trip.Stage == TripStage.Delivered)
        {
            trip.DeliveredAt = DateTime.UtcNow;
            trip.Load.Status = LoadStatus.Delivered;
            trip.Load.UpdatedAt = DateTime.UtcNow;
        }
        Notify(trip.Load.CompanyId, $"تحديث الرحلة ({trip.Load.Goods}): {trip.Stage.Ar(trip.Load)}", $"/Company/Load/{trip.LoadId}");
        return await Save();
    }

    async Task<Result> Save()
    {
        try { await db.SaveChangesAsync(); return Result.Success; }
        catch (DbUpdateException) { db.ChangeTracker.Clear(); return Result.Fail(Changed); }
    }
}
