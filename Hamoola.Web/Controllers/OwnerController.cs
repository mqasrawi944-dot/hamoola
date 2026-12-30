using System.Security.Cryptography;
using Hamoola.Data;
using Hamoola.Models;
using Hamoola.Services;
using Hamoola.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.Controllers;

[Authorize(Roles = Roles.Owner)]
public class OwnerController(AppDbContext db, UserManager<AppUser> users, VerificationService verification) : BaseController
{
    IQueryable<AppUser> Accounts() => db.Users.AsNoTracking().Include(u => u.Driver).Include(u => u.Company).Where(u => u.Driver != null || u.Company != null);

    public async Task<IActionResult> Index() => View(new OwnerHomeVm
    {
        Waiting = await Accounts().Where(u => u.Documents.Any(d => d.Status == VerificationStatus.Pending)).OrderBy(u => u.CreatedAt).ToListAsync(),
        Drivers = await db.Drivers.CountAsync(),
        Companies = await db.Companies.CountAsync(),
        OpenLoads = await db.Loads.CountAsync(l => l.Status == LoadStatus.Open),
        ActiveTrips = await db.Trips.CountAsync(t => t.Stage != TripStage.Delivered),
        DeliveredTotal = await db.Trips.Where(t => t.Stage == TripStage.Delivered).SumAsync(t => (decimal?)t.Price) ?? 0
    });

    public async Task<IActionResult> Users(string? q)
    {
        var list = Accounts();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var s = q.Trim();
            var p = Phone.Normalize(s) ?? s;
            list = list.Where(u => u.FullName.Contains(s) || u.UserName!.Contains(p) || (u.Company != null && u.Company.CompanyName.Contains(s)));
        }
        ViewData["q"] = q;
        return View(await list.OrderByDescending(u => u.CreatedAt).Take(200).ToListAsync());
    }

    public async Task<IActionResult> Account(int id)
    {
        var u = await Accounts().Include(x => x.Documents).Include(x => x.Driver!.Truck).SingleOrDefaultAsync(x => x.Id == id);
        return u is null ? NotFound() : View(u);
    }

    /// <param name="docId">وثيقة وحدة، أو فاضي عشان كل اللي قيد المراجعة.</param>
    [HttpPost]
    public async Task<IActionResult> Review(int id, int? docId, bool approve, string? reason)
    {
        Flash(await verification.Review(id, docId, approve, reason), approve ? "انقبلت" : "انرفضت، وخبّرنا صاحب الحساب");
        return RedirectToAction("Account", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword(int id)
    {
        var u = await users.FindByIdAsync(id.ToString());
        if (u is null || await users.IsInRoleAsync(u, Roles.Owner)) return NotFound();
        var temp = RandomNumberGenerator.GetString("abcdefghjkmnpqrstuvwxyz23456789", 10);
        var r = await users.ResetPasswordAsync(u, await users.GeneratePasswordResetTokenAsync(u), temp);
        if (r.Succeeded)
        {
            await users.SetLockoutEndDateAsync(u, null);
            TempData["temp"] = temp;
        }
        else TempData["err"] = "ما زبط، جرّب مرة ثانية.";
        return RedirectToAction("Account", new { id });
    }

    public async Task<IActionResult> Loads() =>
        View(await db.Loads.AsNoTracking().Include(l => l.Company).Include(l => l.Trip!.Driver.User).OrderByDescending(l => l.CreatedAt).Take(200).ToListAsync());
}
