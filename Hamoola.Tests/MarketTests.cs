using Hamoola.Data;
using Hamoola.Models;
using Hamoola.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Hamoola.Tests;

/// <summary>بتفحص قواعد السوق على SQL Server حقيقي (LocalDB)، بقاعدة مؤقتة بتنحذف بالآخر.</summary>
public class MarketTests : IAsyncLifetime
{
    readonly string _cs = $"Server=(localdb)\\MSSQLLocalDB;Database=Hamoola_Test_{Guid.NewGuid():N};Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
    int _company, _d1, _d2, _pending;

    AppDbContext Db() => new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(_cs).Options);
    MarketService Market(out AppDbContext db) => new(db = Db());

    public async Task InitializeAsync()
    {
        await using var db = Db();
        await db.Database.MigrateAsync();
        AppUser U(string phone) => new() { UserName = phone, NormalizedUserName = phone, PhoneNumber = phone, FullName = "اسم " + phone, City = "عمّان", SecurityStamp = "x" };
        AppUser D(string phone, VerificationStatus s, decimal tons) { var u = U(phone); u.Driver = new() { NationalId = "9" + phone, Status = s, Truck = new() { Make = "مان", Model = "TGX", Year = 2020, MaxTons = tons, Plate = "P" + phone } }; return u; }
        var c = U("790000001"); c.Company = new() { CompanyName = "شركة", CommercialReg = "1", Status = VerificationStatus.Approved };
        var a = D("790000002", VerificationStatus.Approved, 25); var b = D("790000003", VerificationStatus.Approved, 25); var p = D("790000004", VerificationStatus.Pending, 25);
        db.Users.AddRange(c, a, b, p);
        await db.SaveChangesAsync();
        (_company, _d1, _d2, _pending) = (c.Id, a.Id, b.Id, p.Id);
    }

    public async Task DisposeAsync() { await using var db = Db(); await db.Database.EnsureDeletedAsync(); }

    async Task<int> NewLoad(decimal tons = 20, int days = 1, string? gate = "معبر العمري")
    {
        await using var db = Db();
        var l = new Load { CompanyId = _company, FromCity = "دير علا", ToCity = "الرياض", BorderCrossing = gate, DistanceKm = 1320, Goods = "بندورة", Tons = tons, LoadDate = Clock.Today.AddDays(days), PriceMin = 900, PriceMax = 1000 };
        db.Loads.Add(l);
        await db.SaveChangesAsync();
        return l.Id;
    }

    async Task<int> BidId(int load, int driver) { await using var db = Db(); return await db.Bids.Where(b => b.LoadId == load && b.DriverId == driver).Select(b => b.Id).SingleAsync(); }

    [Fact]
    public async Task السائق_غير_الموثق_ما_بيقدم()
    {
        var load = await NewLoad();
        Assert.False((await Market(out _).PlaceBid(_pending, load, 900, null)).Ok);
    }

    [Fact]
    public async Task الوزن_الزايد_والموعد_القديم_والسعر_الغلط_مرفوضين()
    {
        Assert.False((await Market(out _).PlaceBid(_d1, await NewLoad(tons: 30), 900, null)).Ok);
        Assert.False((await Market(out _).PlaceBid(_d1, await NewLoad(days: -1), 900, null)).Ok);
        Assert.False((await Market(out _).PlaceBid(_d1, await NewLoad(), 0, null)).Ok);
        Assert.False((await Market(out _).PlaceBid(_d1, await NewLoad(), -5, null)).Ok);
    }

    [Fact]
    public async Task تعديل_العرض_ما_بيعمل_عرض_ثاني()
    {
        var load = await NewLoad();
        Assert.True((await Market(out _).PlaceBid(_d1, load, 900, null)).Ok);
        Assert.True((await Market(out var db).PlaceBid(_d1, load, 850, "جاهز")).Ok);
        Assert.Equal(850, (await db.Bids.SingleAsync(b => b.LoadId == load)).Amount);
    }

    [Fact]
    public async Task قبول_عرض_بيرفض_الباقي_وبيعمل_رحلة()
    {
        var load = await NewLoad();
        await Market(out _).PlaceBid(_d1, load, 900, null);
        await Market(out _).PlaceBid(_d2, load, 950, null);
        Assert.True((await Market(out var db).AcceptBid(_company, await BidId(load, _d1))).Ok);

        Assert.Equal(LoadStatus.Assigned, (await db.Loads.SingleAsync(l => l.Id == load)).Status);
        Assert.Equal(BidStatus.Rejected, (await db.Bids.SingleAsync(b => b.LoadId == load && b.DriverId == _d2)).Status);
        Assert.Equal(900, (await db.Trips.SingleAsync(t => t.LoadId == load)).Price);
        // ما بينقبل عرض ثاني ولا بيتقدّم عليها
        Assert.False((await Market(out _).AcceptBid(_company, await BidId(load, _d2))).Ok);
        Assert.False((await Market(out _).PlaceBid(_d2, load, 800, null)).Ok);
    }

    [Fact]
    public async Task شركة_ثانية_ما_بتقبل_عروض_غيرها()
    {
        var load = await NewLoad();
        await Market(out _).PlaceBid(_d1, load, 900, null);
        Assert.False((await Market(out _).AcceptBid(_company + 999, await BidId(load, _d1))).Ok);
    }

    [Fact]
    public async Task عرضين_بنفس_اللحظة_بينقبل_واحد_بس()
    {
        var load = await NewLoad();
        await Market(out _).PlaceBid(_d1, load, 900, null);
        await Market(out _).PlaceBid(_d2, load, 950, null);
        int b1 = await BidId(load, _d1), b2 = await BidId(load, _d2);
        var r = await Task.WhenAll(Market(out _).AcceptBid(_company, b1), Market(out _).AcceptBid(_company, b2));
        Assert.Single(r, x => x.Ok);
        await using var db = Db();
        Assert.Equal(1, await db.Trips.CountAsync(t => t.LoadId == load));
        Assert.Equal(1, await db.Bids.CountAsync(b => b.LoadId == load && b.Status == BidStatus.Accepted));
    }

    [Fact]
    public async Task سائقين_بيقدموا_بنفس_اللحظة_والاثنين_بيزبطوا()
    {
        var load = await NewLoad();
        var r = await Task.WhenAll(Market(out _).PlaceBid(_d1, load, 900, null), Market(out _).PlaceBid(_d2, load, 950, null));
        Assert.All(r, x => Assert.True(x.Ok, x.Error));
    }

    [Fact]
    public async Task الرحلة_بتمشي_بالترتيب_وما_بتقفز()
    {
        var load = await NewLoad();
        await Market(out _).PlaceBid(_d1, load, 900, null);
        await Market(out var db).AcceptBid(_company, await BidId(load, _d1));
        var trip = (await db.Trips.SingleAsync(t => t.LoadId == load)).Id;

        Assert.False((await Market(out _).AdvanceTrip(_d1, trip, TripStage.Booked)).Ok);
        Assert.True((await Market(out _).StartTrip(_d1, trip)).Ok);
        Assert.False((await Market(out _).AdvanceTrip(_d2, trip, TripStage.HeadingToPickup)).Ok);
        Assert.True((await Market(out _).AdvanceTrip(_d1, trip, TripStage.HeadingToPickup)).Ok);
        Assert.False((await Market(out _).AdvanceTrip(_d1, trip, TripStage.HeadingToPickup)).Ok); // كبسة مزدوجة
        Assert.True((await Market(out _).AdvanceTrip(_d1, trip, TripStage.Loaded)).Ok);
        Assert.True((await Market(out _).AdvanceTrip(_d1, trip, TripStage.AtBorder)).Ok);

        await using var check = Db();
        Assert.Equal(LoadStatus.Delivered, (await check.Loads.SingleAsync(l => l.Id == load)).Status);
        Assert.NotNull((await check.Trips.SingleAsync(t => t.Id == trip)).DeliveredAt);
    }

    [Fact]
    public async Task رحلة_وحدة_شغالة_بنفس_الوقت()
    {
        var trips = new List<int>();
        foreach (var load in new[] { await NewLoad(), await NewLoad() })
        {
            await Market(out _).PlaceBid(_d1, load, 900, null);
            await Market(out var db).AcceptBid(_company, await BidId(load, _d1));
            trips.Add((await db.Trips.SingleAsync(t => t.LoadId == load)).Id);
        }
        Assert.True((await Market(out _).StartTrip(_d1, trips[0])).Ok);
        Assert.False((await Market(out _).StartTrip(_d1, trips[1])).Ok);
    }

    [Fact]
    public void النقل_الداخلي_ما_فيه_معبر() =>
        Assert.Equal(TripStage.Delivered, MarketService.Next(TripStage.Loaded, new Load()));

    [Theory]
    [InlineData("0791234567", "791234567")]
    [InlineData("+962 79 123 4567", "791234567")]
    [InlineData("00962781234567", "781234567")]
    [InlineData("٠٧٧١٢٣٤٥٦٧", "771234567")]
    [InlineData("061234567", null)]
    [InlineData("79123", null)]
    public void توحيد_الهاتف(string input, string? expected) => Assert.Equal(expected, Phone.Normalize(input));
}
