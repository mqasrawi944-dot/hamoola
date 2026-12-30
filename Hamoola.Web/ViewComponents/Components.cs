using System.Security.Claims;
using Hamoola.Data;
using Hamoola.Models;
using Hamoola.Services;
using Hamoola.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.ViewComponents;

/// <summary>الشريط اللي فوق: الاسم، حالة التوثيق، والإشعارات.</summary>
public class TopNav(AppDbContext db) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var id = int.Parse(UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var u = await db.Users.AsNoTracking().Include(x => x.Driver).Include(x => x.Company).SingleAsync(x => x.Id == id);
        var role = u.Driver is not null ? Roles.Driver : u.Company is not null ? Roles.Company : Roles.Owner;
        var status = u.Driver?.Status ?? u.Company?.Status;
        var badge = role switch
        {
            Roles.Driver => await db.Bids.CountAsync(b => b.DriverId == id && b.Status == BidStatus.Pending),
            Roles.Company => await db.Bids.CountAsync(b => b.Load.CompanyId == id && b.Status == BidStatus.Pending),
            _ => await db.Users.CountAsync(x => x.Documents.Any(d => d.Status == VerificationStatus.Pending))
        };
        var notes = await db.Notifications.AsNoTracking().Where(n => n.UserId == id).OrderByDescending(n => n.CreatedAt).Take(8).ToListAsync();
        return View(new NavVm(u.Company?.CompanyName ?? u.FullName, role, status is null ? "مدير" : status == VerificationStatus.Rejected ? "في وثيقة مرفوضة" : status.Value.Ar(),
            status?.Pill() ?? "g", notes, await db.Notifications.CountAsync(n => n.UserId == id && !n.IsRead), badge));
    }
}

/// <summary>الشارع: رحلة السائق الحالية والشاحنة ماشية عليه.</summary>
public class TripStrip(AppDbContext db, MarketService market) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var id = int.Parse(UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var me = await db.Drivers.AsNoTracking().Include(d => d.User).Include(d => d.Truck).SingleAsync(d => d.UserId == id);
        var trips = await db.Trips.AsNoTracking().Include(t => t.Load).ThenInclude(l => l.Company).ThenInclude(c => c.User)
            .Where(t => t.DriverId == id && t.Stage != TripStage.Delivered).OrderBy(t => t.Load.LoadDate).ToListAsync();
        var fitting = await market.OpenLoads().CountAsync(l => l.TruckType == me.Truck.Type && l.Tons <= me.Truck.MaxTons);
        return View(new TripStripVm(trips.FirstOrDefault(t => t.Stage != TripStage.Booked), me.User.FullName.Split(' ')[0],
            trips.FirstOrDefault(t => t.Stage == TripStage.Booked), fitting, TempData["prev"] as int?));
    }
}
