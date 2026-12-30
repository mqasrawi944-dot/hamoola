using System.Globalization;
using Hamoola.Data;
using Hamoola.Models;
using Hamoola.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1) قاعدة البيانات
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")
        ?? throw new InvalidOperationException("ناقص ConnectionStrings:Default")));

// 2) الحسابات والأدوار (كلمات المرور بتنحفظ مشفّرة Hash)
builder.Services.AddIdentity<AppUser, IdentityRole<int>>(o =>
    {
        o.Password.RequiredLength = 8;
        o.Password.RequireDigit = o.Password.RequireUppercase = o.Password.RequireLowercase = o.Password.RequireNonAlphanumeric = false;
        o.Password.RequiredUniqueChars = 4;
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Home/Denied";
    o.ExpireTimeSpan = TimeSpan.FromDays(14);
    o.SlidingExpiration = true;
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});

// 3) قواعد المشروع
builder.Services.AddScoped<MarketService>();
builder.Services.AddScoped<VerificationService>();
builder.Services.AddSingleton<FileStorage>();
builder.Services.AddScoped<Seeder>();

// 4) الصفحات، وكل POST لازم معه Anti-forgery token
builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    var m = o.ModelBindingMessageProvider;
    m.SetValueMustNotBeNullAccessor(_ => "هاي الخانة مطلوبة");
    m.SetValueMustBeANumberAccessor(_ => "لازم يكون رقم");
    m.SetAttemptedValueIsInvalidAccessor((_, _) => "القيمة مش صحيحة");
    m.SetValueIsInvalidAccessor(_ => "القيمة مش صحيحة");
    m.SetMissingBindRequiredValueAccessor(_ => "هاي الخانة مطلوبة");
});

var app = builder.Build();

// أرقام وفواصل ثابتة مهما كانت لغة الجهاز
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
app.UseRequestLocalization(o => o.SetDefaultCulture("en-US"));

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.XContentTypeOptions = "nosniff";
    ctx.Response.Headers.XFrameOptions = "DENY";
    await next();
});
app.UseStatusCodePagesWithReExecute("/Home/Status/{0}");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

// بيعمل الجداول أول مرة، وبيضيف المدير والبيانات التجريبية
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    await scope.ServiceProvider.GetRequiredService<Seeder>().Run();
}

app.Run();
