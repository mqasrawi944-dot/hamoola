using Hamoola.Data;
using Hamoola.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.Controllers;

public class HomeController(AppDbContext db) : BaseController
{
    /// <summary>كل واحد بيروح على داشبورده حسب دوره، بدون ما يختار.</summary>
    public IActionResult Index() =>
        User.IsInRole(Roles.Owner) ? RedirectToAction("Index", "Owner")
        : User.IsInRole(Roles.Company) ? RedirectToAction("Index", "Company")
        : User.IsInRole(Roles.Driver) ? RedirectToAction("Index", "Driver")
        : RedirectToAction("Login", "Account");

    [HttpPost, Authorize]
    public async Task<IActionResult> ReadNotifications()
    {
        await db.Notifications.Where(n => n.UserId == UserId && !n.IsRead).ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        return NoContent();
    }

    public IActionResult Denied() => View("Message", ("ما عندك صلاحية لهاي الصفحة", "هاي الصفحة لنوع حساب ثاني."));

    [Route("/Home/Status/{code:int}"), IgnoreAntiforgeryToken]
    public IActionResult Status(int code) => View("Message", code == 404 ? ("الصفحة مش موجودة", "يمكن الرابط غلط أو انحذف.") : ("ما زبط الطلب", "حدّث الصفحة وجرّب مرة ثانية."));

    [IgnoreAntiforgeryToken, ResponseCache(NoStore = true, Duration = 0)]
    public IActionResult Error() => View("Message", ("صار خطأ عنا", "جرّب مرة ثانية بعد شوي."));
}
