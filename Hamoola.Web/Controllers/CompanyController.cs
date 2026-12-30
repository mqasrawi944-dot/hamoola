using Hamoola.Data;
using Hamoola.Models;
using Hamoola.Services;
using Hamoola.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.Controllers;

[Authorize(Roles = Roles.Company)]
public class CompanyController(AppDbContext db, MarketService market, VerificationService verification) : BaseController
{
    public async Task<IActionResult> Index()
    {
        var id = UserId;
        var me = await db.Companies.AsNoTracking().Include(c => c.User).SingleAsync(c => c.UserId == id);
        var rows = await db.Loads.AsNoTracking().Where(l => l.CompanyId == id).OrderBy(l => l.Status).ThenBy(l => l.LoadDate)
            .Select(l => new CompanyLoadRow(l, l.Bids.Count(b => b.Status == BidStatus.Pending), l.Trip == null ? null : (TripStage?)l.Trip.Stage)).ToListAsync();
        return View(new CompanyLoadsVm(me, rows));
    }

    public async Task<IActionResult> Load(int id)
    {
        var uid = UserId;
        var load = await db.Loads.AsNoTracking().AsSplitQuery()
            .Include(l => l.Bids.Where(b => b.Status != BidStatus.Withdrawn)).ThenInclude(b => b.Driver.User)
            .Include(l => l.Bids).ThenInclude(b => b.Driver.Truck)
            .Include(l => l.Trip!.Driver.User).Include(l => l.Trip!.Driver.Truck)
            .SingleOrDefaultAsync(l => l.Id == id && l.CompanyId == uid);
        return load is null ? NotFound() : View(load);
    }

    [HttpGet]
    public IActionResult Create() => View("LoadForm", new LoadFormVm { LoadDate = Clock.Today.AddDays(1) });

    [HttpPost]
    public async Task<IActionResult> Create(LoadFormVm vm)
    {
        if (!ModelState.IsValid) return View("LoadForm", vm);
        var load = new Load { CompanyId = UserId, CreatedAt = DateTime.UtcNow };
        vm.CopyTo(load);
        db.Loads.Add(load);
        await db.SaveChangesAsync();
        TempData["ok"] = "نزلت الحمولة";
        return RedirectToAction("Load", new { id = load.Id });
    }

    /// <summary>التعديل مسموح بس قبل ما يوصل أي عرض، عشان السائق ما يتغيّر عليه الاتفاق.</summary>
    Task<Load?> Editable(int id)
    {
        var uid = UserId;
        return db.Loads.SingleOrDefaultAsync(l => l.Id == id && l.CompanyId == uid && l.Status == LoadStatus.Open && !l.Bids.Any(b => b.Status == BidStatus.Pending));
    }

    IActionResult NotEditable(int id)
    {
        TempData["err"] = "ما بتقدر تعدّل بعد ما وصلت عروض. الغيها ونزّل وحدة جديدة.";
        return RedirectToAction("Load", new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) => await Editable(id) is { } l ? View("LoadForm", LoadFormVm.From(l)) : NotEditable(id);

    [HttpPost]
    public async Task<IActionResult> Edit(int id, LoadFormVm vm)
    {
        if (await Editable(id) is not { } load) return NotEditable(id);
        vm.Id = id;
        if (!ModelState.IsValid) return View("LoadForm", vm);
        vm.CopyTo(load);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotEditable(id); }
        TempData["ok"] = "تعدّلت الحمولة";
        return RedirectToAction("Load", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        Flash(await market.CancelLoad(UserId, id), "انلغت الحمولة");
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Accept(int id, int loadId)
    {
        Flash(await market.AcceptBid(UserId, id), "تم! انحجز السائق وخبّرناه");
        return RedirectToAction("Load", new { id = loadId });
    }

    public async Task<IActionResult> Profile() =>
        View(await db.Users.AsNoTracking().Include(x => x.Documents).Include(x => x.Company).SingleAsync(x => x.Id == UserId));

    [HttpPost]
    public async Task<IActionResult> Upload(DocumentType type, IFormFile? file)
    {
        Flash(await verification.Replace(UserId, type, file), "ارتفعت الوثيقة، وبنراجعها قريب");
        return RedirectToAction("Profile");
    }
}
