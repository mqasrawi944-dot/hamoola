using Hamoola.Models;
using Hamoola.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.Data;

/// <summary>أول تشغيل: الأدوار، حساب المدير من الإعدادات، وبيانات تجريبية (بالتطوير بس).</summary>
public class Seeder(AppDbContext db, UserManager<AppUser> users, RoleManager<IdentityRole<int>> roles, IConfiguration config, IWebHostEnvironment env, FileStorage files)
{
    const string DemoFile = "demo.webp";

    public async Task Run()
    {
        foreach (var r in new[] { Roles.Driver, Roles.Company, Roles.Owner })
            if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole<int>(r));

        var phone = Phone.Normalize(config["Seed:OwnerPhone"]);
        var password = config["Seed:OwnerPassword"];
        if (phone is not null && !string.IsNullOrEmpty(password) && await users.FindByNameAsync(phone) is null)
            await Create(new AppUser { FullName = "مدير المنصّة", City = "عمّان" }, phone, password, Roles.Owner);

        if (env.IsDevelopment() && config.GetValue<bool>("Seed:Demo") && !await db.Loads.AnyAsync()) await Demo();
    }

    async Task<AppUser> Create(AppUser u, string phone, string password, string role)
    {
        u.UserName = u.PhoneNumber = phone;
        u.CreatedAt = DateTime.UtcNow;
        var r = await users.CreateAsync(u, password);
        if (!r.Succeeded) throw new InvalidOperationException("Seed: " + string.Join(", ", r.Errors.Select(e => e.Description)));
        await users.AddToRoleAsync(u, role);
        return u;
    }

    static List<Document> Docs(DocumentType[] types, VerificationStatus s) => types.Where(t => t.IsRequired())
        .Select(t => new Document { Type = t, StoredName = DemoFile, OriginalName = DemoFile, ContentType = "image/webp", Status = s, UploadedAt = DateTime.UtcNow }).ToList();

    async Task Demo()
    {
        const string pass = "Hamoola123";
        files.CopyIn(Path.Combine(env.WebRootPath, "img", "truck.webp"), DemoFile);

        Task<AppUser> Company(string phone, string who, string name, string reg, string city, VerificationStatus s = VerificationStatus.Approved) =>
            Create(new AppUser
            {
                FullName = who, City = city, Documents = Docs(Labels.CompanyDocs, s),
                Company = new CompanyProfile { CompanyName = name, CommercialReg = reg, GoodsTypes = "خضار وفواكه", Destinations = "السعودية", MonthlyVolume = "10 – 30", LoadingLocation = city, Status = s }
            }, phone, pass, Roles.Company);

        Task<AppUser> Driver(string phone, string name, string nid, string plate, TruckType type, decimal tons, string make, string model, VerificationStatus s = VerificationStatus.Approved) =>
            Create(new AppUser
            {
                FullName = name, City = "عمّان", Documents = Docs(Labels.DriverDocs, s),
                Driver = new DriverProfile { NationalId = nid, Status = s, Truck = new Truck { Type = type, Make = make, Model = model, Year = 2018, MaxTons = tons, Plate = plate } }
            }, phone, pass, Roles.Driver);

        var c1 = await Company("790000011", "سامر علي", "مزارع الوادي", "100001", "البلقاء");
        var c2 = await Company("790000012", "رائد حسن", "شركة السهل للتصدير", "100002", "المفرق");
        await Company("790000013", "هاني عمر", "مؤسسة الثمار", "100003", "عمّان", VerificationStatus.Pending);
        var d1 = await Driver("790000021", "أحمد العلي", "9000000001", "10-12345", TruckType.Refrigerated, 25, "مرسيدس", "أكتروس");
        var d2 = await Driver("790000022", "خالد يوسف", "9000000002", "10-54321", TruckType.Refrigerated, 26, "فولفو", "FH16");
        await Driver("790000023", "محمود سالم", "9000000003", "10-77777", TruckType.Curtain, 24, "سكانيا", "R450", VerificationStatus.Pending);

        Load L(AppUser c, string from, string to, Region r, string? gate, int km, string goods, decimal tons, TruckType t, int days, decimal lo, decimal hi) => new()
        {
            CompanyId = c.Id, FromCity = from, ToCity = to, Region = r, BorderCrossing = gate, DistanceKm = km, Goods = goods, Tons = tons, TruckType = t,
            LoadDate = Clock.Today.AddDays(days), PriceMin = lo, PriceMax = hi, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        var loads = new[]
        {
            L(c1, "دير علا", "الرياض", Region.SaudiArabia, "معبر العمري", 1320, "بندورة وخيار", 22, TruckType.Refrigerated, 1, 900, 1050),
            L(c2, "المفرق", "بغداد", Region.Iraq, "معبر الكرامة", 850, "بطاطا", 24, TruckType.Refrigerated, 2, 780, 920),
            L(c1, "السوق المركزي، عمّان", "جدة", Region.SaudiArabia, "معبر المدورة", 1250, "فواكه مشكلة", 18, TruckType.Refrigerated, 1, 950, 1150),
            L(c2, "سحاب", "الدمام", Region.SaudiArabia, "معبر العمري", 1650, "مواد غذائية معلّبة", 25, TruckType.Curtain, 3, 1000, 1200),
            L(c1, "الأغوار الشمالية", "الكويت", Region.Gulf, "معبر العمري", 1500, "فلفل وباذنجان", 20, TruckType.Refrigerated, 4, 1150, 1350),
            L(c2, "الزرقاء", "العقبة", Region.Jordan, null, 350, "ألبان مبرّدة", 14, TruckType.Refrigerated, 1, 280, 340)
        };
        db.Loads.AddRange(loads);
        await db.SaveChangesAsync();
        db.Bids.AddRange(
            new Bid { LoadId = loads[0].Id, DriverId = d2.Id, Amount = 990, Note = "جاهز من الصبح", CreatedAt = DateTime.UtcNow },
            new Bid { LoadId = loads[1].Id, DriverId = d1.Id, Amount = 850, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();
    }
}
