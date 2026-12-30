using Hamoola.Data;
using Hamoola.Models;
using Hamoola.Services;
using Hamoola.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.Controllers;

[Authorize(Roles = Roles.Driver)]
public class DriverController(AppDbContext db, MarketService market, VerificationService verification) : BaseController
{
    Task<DriverProfile> Me() => db.Drivers.AsNoTracking().Include(d => d.Truck).Include(d => d.User).SingleAsync(d => d.UserId == UserId);

    async Task<List<LoadCard>> Cards(IQueryable<Load> q, DriverProfile me)
    {
        var id = UserId;
        var rows = await q.AsNoTracking().Include(l => l.Company).Select(l => new
        {
            Load = l,
            l.Company,
            Count = l.Bids.Count(b => b.Status == BidStatus.Pending),
            Mine = l.Bids.FirstOrDefault(b => b.DriverId == id && b.Status != BidStatus.Withdrawn)
        }).ToListAsync();
        return rows.Select(r => new LoadCard(r.Load, r.Count, r.Mine, r.Load.TruckType == me.Truck.Type && r.Load.Tons <= me.Truck.MaxTons)).ToList();
    }

    public async Task<IActionResult> Index(LoadFilter f)
    {
        var me = await Me();
        var q = market.OpenLoads();
        if (f.Region is not null) q = q.Where(l => l.Region == f.Region);
        if (!f.All) q = q.Where(l => l.TruckType == me.Truck.Type && l.Tons <= me.Truck.MaxTons);
        if (!string.IsNullOrWhiteSpace(f.Q))
        {
            var s = f.Q.Trim();
            q = q.Where(l => l.FromCity.Contains(s) || l.ToCity.Contains(s) || l.Goods.Contains(s) || l.Company.CompanyName.Contains(s));
        }
        q = f.Sort switch
        {
            "pay" => q.OrderByDescending(l => l.PriceMax),
            "few" => q.OrderBy(l => l.Bids.Count(b => b.Status == BidStatus.Pending)),
            _ => q.OrderBy(l => l.LoadDate).ThenByDescending(l => l.Id)
        };
        var cards = await Cards(q.Take(100), me);
        return View(new DriverLoadsVm { Filter = f, Driver = me, Loads = cards, Selected = cards.FirstOrDefault(c => c.Load.Id == f.Id) ?? cards.FirstOrDefault() });
    }

    /// <summary>تفاصيل حمولة وحدة، بتتحمّل جوا الصفحة بدون تحديث.</summary>
    public async Task<IActionResult> Details(int id)
    {
        var me = await Me();
        var card = (await Cards(market.OpenLoads().Where(l => l.Id == id), me)).SingleOrDefault();
        return card is null ? NotFound() : PartialView("_LoadDetails", new LoadDetailsVm(card, me));
    }

    [HttpPost]
    public async Task<IActionResult> Bid(int loadId, decimal? amount, string? note)
    {
        var r = await market.PlaceBid(UserId, loadId, amount ?? 0, note);
        Flash(r, $"وصل عرضك للتاجر: {(amount ?? 0).Money()}");
        return r.Ok ? RedirectToAction("Bids") : RedirectToAction("Index", new { id = loadId, all = true });
    }

    [HttpPost]
    public async Task<IActionResult> Withdraw(int id)
    {
        Flash(await market.WithdrawBid(UserId, id), "انسحب عرضك");
        return RedirectToAction("Bids");
    }

    public async Task<IActionResult> Bids()
    {
        var id = UserId;
        var bids = await db.Bids.AsNoTracking().Include(b => b.Load).ThenInclude(l => l.Trip).Include(b => b.Load.Company).ThenInclude(c => c.User)
            .Where(b => b.DriverId == id && b.Status != BidStatus.Withdrawn && b.Load.Status != LoadStatus.Delivered)
            .OrderByDescending(b => b.Status == BidStatus.Accepted).ThenBy(b => b.Status).ThenByDescending(b => b.CreatedAt).Take(100).ToListAsync();
        return View(bids);
    }

    public async Task<IActionResult> Trips()
    {
        var id = UserId;
        var trips = await db.Trips.AsNoTracking().Include(t => t.Load).Where(t => t.DriverId == id).OrderByDescending(t => t.DeliveredAt).ToListAsync();
        return View(new DriverTripsVm(trips.Where(t => t.Stage == TripStage.Delivered).ToList(), trips.Where(t => t.Stage == TripStage.Booked).OrderBy(t => t.Load.LoadDate).ToList()));
    }

    [HttpPost]
    public async Task<IActionResult> Start(int id)
    {
        Flash(await market.StartTrip(UserId, id), "بالسلامة! رحلتك بدت");
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Advance(int id, TripStage from)
    {
        var r = await market.AdvanceTrip(UserId, id, from);
        Flash(r, "تمام، خبّرنا التاجر");
        if (r.Ok) TempData["prev"] = (int)from;
        var done = r.Ok && await db.Trips.AnyAsync(t => t.Id == id && t.Stage == TripStage.Delivered);
        if (done) TempData["ok"] = "يعطيك العافية! تم التسليم وانضاف المبلغ لدخلك";
        return RedirectToAction(done ? "Trips" : "Index");
    }

    public async Task<IActionResult> Truck()
    {
        var u = await db.Users.AsNoTracking().Include(x => x.Documents).Include(x => x.Driver!.Truck).SingleAsync(x => x.Id == UserId);
        return View(u);
    }

    [HttpPost]
    public async Task<IActionResult> Upload(DocumentType type, IFormFile? file)
    {
        Flash(await verification.Replace(UserId, type, file), "ارتفعت الوثيقة، وبنراجعها قريب");
        return RedirectToAction("Truck");
    }
}
