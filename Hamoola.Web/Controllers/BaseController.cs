using System.Security.Claims;
using Hamoola.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hamoola.Controllers;

public abstract class BaseController : Controller
{
    protected int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>بتحط رسالة نجاح أو خطأ بتظهر بالصفحة الجاية.</summary>
    protected void Flash(Result r, string success)
    {
        if (r.Ok) TempData["ok"] = success;
        else TempData["err"] = r.Error;
    }
}
