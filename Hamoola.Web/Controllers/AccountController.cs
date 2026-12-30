using Hamoola.Data;
using Hamoola.Models;
using Hamoola.Services;
using Hamoola.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.Controllers;

public class AccountController(AppDbContext db, UserManager<AppUser> users, SignInManager<AppUser> signIn, FileStorage files, ILogger<AccountController> log) : BaseController
{
    const long MaxRequest = 60 * 1024 * 1024;

    // الخانة الفاضية بتوصل null، والفحص بيرجّع رسالتها بعدين
    static string Clean(string? s) => s?.Trim() ?? "";

    [HttpGet]
    public IActionResult Login(string? returnUrl) =>
        User.Identity!.IsAuthenticated ? RedirectToAction("Index", "Home") : View(new LoginVm { ReturnUrl = returnUrl });

    [HttpPost]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var r = await signIn.PasswordSignInAsync(Phone.Normalize(vm.Phone) ?? "-", vm.Password, isPersistent: true, lockoutOnFailure: true);
        if (r.Succeeded) return Url.IsLocalUrl(vm.ReturnUrl) ? LocalRedirect(vm.ReturnUrl) : RedirectToAction("Index", "Home");
        ModelState.AddModelError("", r.IsLockedOut ? "محاولات كثيرة غلط. جرّب بعد ربع ساعة." : "رقم الهاتف أو كلمة المرور غلط.");
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Register() => User.Identity!.IsAuthenticated ? RedirectToAction("Index", "Home") : View();

    public IActionResult Forgot() => View("~/Views/Home/Message.cshtml", ("نسيت كلمة المرور؟", "تواصل مع إدارة المنصّة، وبعد ما يتأكدوا منك بيعطوك كلمة مرور مؤقتة تدخل فيها وتغيّرها."));

    [HttpPost, RequestSizeLimit(MaxRequest), RequestFormLimits(MultipartBodyLengthLimit = MaxRequest)]
    public Task<IActionResult> RegisterDriver([FromForm] DriverRegisterVm vm) => Register(vm, Roles.Driver, new AppUser
    {
        FullName = Clean(vm.FullName),
        Driver = new DriverProfile
        {
            NationalId = Phone.Digits(Clean(vm.NationalId)),
            Truck = new Truck
            {
                Type = vm.TruckType ?? default, Make = vm.Make, Model = Clean(vm.TruckModel), Year = vm.Year ?? 0, MaxTons = vm.MaxTons ?? 0, Plate = Clean(vm.Plate)
            }
        }
    });

    [HttpPost, RequestSizeLimit(MaxRequest), RequestFormLimits(MultipartBodyLengthLimit = MaxRequest)]
    public Task<IActionResult> RegisterCompany([FromForm] CompanyRegisterVm vm) => Register(vm, Roles.Company, new AppUser
    {
        FullName = Clean(vm.ContactName),
        Company = new CompanyProfile
        {
            CompanyName = Clean(vm.CompanyName), CommercialReg = Clean(vm.CommercialReg), NeedsCooling = vm.NeedsCooling, MonthlyVolume = vm.MonthlyVolume,
            GoodsTypes = string.Join("، ", vm.Goods), Destinations = string.Join("، ", vm.Destinations), LoadingLocation = Clean(vm.LoadingLocation)
        }
    });

    /// <summary>بترجّع JSON: يا رابط الداشبورد، يا الأخطاء حسب اسم الخانة (عشان الصور ما تنمسح من الصفحة).</summary>
    async Task<IActionResult> Register(RegisterVm vm, string role, AppUser user)
    {
        var phone = Phone.Normalize(vm.Phone);
        if (phone is not null && await users.FindByNameAsync(phone) is not null) ModelState.AddModelError(nameof(vm.Phone), "هاد الرقم إله حساب. سجّل دخول.");
        if (user.Driver is { } d)
        {
            if (await db.Drivers.AnyAsync(x => x.NationalId == d.NationalId)) ModelState.AddModelError("NationalId", "الرقم الوطني مسجّل من قبل");
            if (await db.Trucks.AnyAsync(x => x.Plate == d.Truck.Plate)) ModelState.AddModelError("Plate", "رقم اللوحة مسجّل من قبل");
        }
        if (user.Company is { } c && await db.Companies.AnyAsync(x => x.CommercialReg == c.CommercialReg)) ModelState.AddModelError("CommercialReg", "رقم السجل مسجّل من قبل");

        foreach (var type in vm.DocTypes)
        {
            var f = Request.Form.Files.GetFile(type.ToString());
            var error = f is null ? (type.IsRequired() ? "هاي الوثيقة مطلوبة" : null) : await files.Check(f, type.ImageOnly());
            if (error is not null) ModelState.AddModelError(type.ToString(), error);
        }
        if (!ModelState.IsValid) return Errors();

        user.UserName = user.PhoneNumber = phone;
        user.City = vm.City;
        user.CreatedAt = DateTime.UtcNow;

        // المستخدم والدور والوثائق: يا كلهم بينحفظوا يا ولا واحد
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            foreach (var type in vm.DocTypes)
                if (Request.Form.Files.GetFile(type.ToString()) is { } f)
                {
                    var doc = new Document { Type = type };
                    await files.Fill(doc, f);
                    user.Documents.Add(doc);
                }

            var r = await users.CreateAsync(user, vm.Password);
            if (r.Succeeded) r = await users.AddToRoleAsync(user, role);
            if (!r.Succeeded)
            {
                Cleanup(user);
                foreach (var e in r.Errors)
                    if (e.Code.StartsWith("Password")) ModelState.AddModelError(nameof(vm.Password), "كلمة المرور ضعيفة، نوّع الأحرف شوي");
                    else ModelState.AddModelError(nameof(vm.Phone), "ما زبط التسجيل بهاد الرقم");
                return Errors();
            }
            await tx.CommitAsync();
        }
        catch (Exception ex)
        {
            Cleanup(user);
            log.LogError(ex, "Registration failed");
            if (ex is not DbUpdateException) throw;
            ModelState.AddModelError("", "في معلومة مسجّلة من قبل. تأكد من الرقم الوطني أو اللوحة أو السجل.");
            return Errors();
        }
        await signIn.SignInAsync(user, isPersistent: true);
        return Json(new { url = Url.Action("Index", role) });
    }

    void Cleanup(AppUser u) { foreach (var d in u.Documents.Where(d => d.StoredName != "")) files.Delete(d.StoredName); }

    BadRequestObjectResult Errors() => BadRequest(new
    {
        errors = ModelState.Where(x => x.Value!.Errors.Count > 0).ToDictionary(x => x.Key, x => x.Value!.Errors[0].ErrorMessage)
    });

    [HttpGet, Authorize]
    public IActionResult Password() => View(new ChangePasswordVm());

    [HttpPost, Authorize]
    public async Task<IActionResult> Password(ChangePasswordVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var u = (await users.GetUserAsync(User))!;
        var r = await users.ChangePasswordAsync(u, vm.Current, vm.New);
        if (!r.Succeeded)
        {
            var wrong = r.Errors.Any(e => e.Code == "PasswordMismatch");
            ModelState.AddModelError(wrong ? nameof(vm.Current) : nameof(vm.New), wrong ? "كلمة المرور الحالية غلط" : "كلمة المرور ضعيفة، نوّع الأحرف شوي");
            return View(vm);
        }
        await signIn.RefreshSignInAsync(u);
        TempData["ok"] = "تغيّرت كلمة المرور";
        return RedirectToAction("Index", "Home");
    }
}
