using System.ComponentModel.DataAnnotations;
using Hamoola.Models;

namespace Hamoola.ViewModels;

/// <summary>فلاتر صفحة الحمولات، بتيجي من رابط الصفحة (GET).</summary>
public class LoadFilter
{
    public Region? Region { get; set; }
    public bool All { get; set; }
    public string? Q { get; set; }
    public string Sort { get; set; } = "day";
    public int? Id { get; set; }
}

public record LoadCard(Load Load, int BidCount, Bid? MyBid, bool Fits);

public class DriverLoadsVm
{
    public required LoadFilter Filter { get; init; }
    public required DriverProfile Driver { get; init; }
    public required List<LoadCard> Loads { get; init; }
    public LoadCard? Selected { get; init; }
}

public record LoadDetailsVm(LoadCard Card, DriverProfile Driver);

public record DriverTripsVm(List<Trip> Done, List<Trip> Booked);

public class LoadFormVm : IValidatableObject
{
    public int Id { get; set; }
    [Display(Name = "من وين؟"), Required(ErrorMessage = "اكتب مكان التحميل"), StringLength(80, MinimumLength = 2, ErrorMessage = "المكان بين حرفين و 80 حرف")] public string FromCity { get; set; } = "";
    [Display(Name = "لوين؟"), Required(ErrorMessage = "اكتب مكان التسليم"), StringLength(80, MinimumLength = 2, ErrorMessage = "المكان بين حرفين و 80 حرف")] public string ToCity { get; set; } = "";
    [Display(Name = "البلد"), Required(ErrorMessage = "اختار البلد"), EnumDataType(typeof(Region))] public Region? Region { get; set; }
    [Display(Name = "المعبر")] public string? BorderCrossing { get; set; }
    [Display(Name = "المسافة"), Required(ErrorMessage = "اكتب المسافة"), Range(1, 8000, ErrorMessage = "المسافة بين 1 و 8000 كم")] public int? DistanceKm { get; set; }
    [Display(Name = "شو البضاعة؟"), Required(ErrorMessage = "اكتب نوع البضاعة"), StringLength(100, MinimumLength = 2, ErrorMessage = "البضاعة بين حرفين و 100 حرف")] public string Goods { get; set; } = "";
    [Display(Name = "الوزن"), Required(ErrorMessage = "اكتب الوزن"), Range(typeof(decimal), "0.1", "100", ErrorMessage = "الوزن لحد 100 طن")] public decimal? Tons { get; set; }
    [Display(Name = "نوع الشاحنة"), Required(ErrorMessage = "اختار نوع الشاحنة"), EnumDataType(typeof(TruckType))] public TruckType? TruckType { get; set; }
    [Display(Name = "يوم التحميل"), Required(ErrorMessage = "اختار يوم التحميل"), DataType(DataType.Date)] public DateOnly? LoadDate { get; set; }
    [Display(Name = "السعر المتوقع: من"), Required(ErrorMessage = "اكتب أقل سعر"), Range(typeof(decimal), "1", "20000", ErrorMessage = "السعر بين 1 و 20,000")] public decimal? PriceMin { get; set; }
    [Display(Name = "إلى"), Required(ErrorMessage = "اكتب أعلى سعر"), Range(typeof(decimal), "1", "20000", ErrorMessage = "السعر بين 1 و 20,000")] public decimal? PriceMax { get; set; }
    [Display(Name = "ملاحظات للسائق (اختياري)"), StringLength(400, ErrorMessage = "الملاحظات أطول من 400 حرف")] public string? Notes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext _)
    {
        if (LoadDate < Clock.Today) yield return new("يوم التحميل راح، اختار يوم جاي", [nameof(LoadDate)]);
        if (LoadDate > Clock.Today.AddDays(90)) yield return new("بتقدر تنزّل لحد 90 يوم لقدام", [nameof(LoadDate)]);
        if (PriceMax < PriceMin) yield return new("لازم يكون أعلى من السعر الأول", [nameof(PriceMax)]);
        if (Region == Models.Region.Jordan && BorderCrossing is not null) yield return new("النقل الداخلي ما بده معبر", [nameof(BorderCrossing)]);
        if (Region is not null && Region != Models.Region.Jordan && !Labels.Crossings.Contains(BorderCrossing)) yield return new("اختار المعبر", [nameof(BorderCrossing)]);
    }

    public void CopyTo(Load l)
    {
        (l.FromCity, l.ToCity, l.Region, l.BorderCrossing, l.DistanceKm) = (FromCity.Trim(), ToCity.Trim(), Region!.Value, BorderCrossing, DistanceKm!.Value);
        (l.Goods, l.Tons, l.TruckType, l.LoadDate) = (Goods.Trim(), Tons!.Value, TruckType!.Value, LoadDate!.Value);
        (l.PriceMin, l.PriceMax, l.Notes, l.UpdatedAt) = (PriceMin!.Value, PriceMax!.Value, Notes?.Trim(), DateTime.UtcNow);
    }

    public static LoadFormVm From(Load l) => new()
    {
        Id = l.Id, FromCity = l.FromCity, ToCity = l.ToCity, Region = l.Region, BorderCrossing = l.BorderCrossing, DistanceKm = l.DistanceKm, Goods = l.Goods,
        Tons = l.Tons, TruckType = l.TruckType, LoadDate = l.LoadDate, PriceMin = l.PriceMin, PriceMax = l.PriceMax, Notes = l.Notes
    };
}

public record CompanyLoadRow(Load Load, int BidCount, TripStage? Stage);
public record CompanyLoadsVm(CompanyProfile Company, List<CompanyLoadRow> Loads);
public record DocsVm(AppUser User, DocumentType[] Types, bool CanUpload);

public class OwnerHomeVm
{
    public required List<AppUser> Waiting { get; init; }
    public int Drivers { get; init; }
    public int Companies { get; init; }
    public int OpenLoads { get; init; }
    public int ActiveTrips { get; init; }
    public decimal DeliveredTotal { get; init; }
}

public record NavVm(string Name, string? Role, string? Status, string StatusPill, List<Notification> Notes, int Unread, int Badge);
public record TripStripVm(Trip? Trip, string DriverFirstName, Trip? NextBooked, int Fitting, int? PreviousStage);
