using System.ComponentModel.DataAnnotations;
using Hamoola.Models;

namespace Hamoola.ViewModels;

public class LoginVm
{
    [Required(ErrorMessage = "اكتب رقم هاتفك")] public string Phone { get; set; } = "";
    [Required(ErrorMessage = "اكتب كلمة المرور"), DataType(DataType.Password)] public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}

public class ChangePasswordVm
{
    [Required(ErrorMessage = "اكتب كلمة المرور الحالية"), DataType(DataType.Password)] public string Current { get; set; } = "";
    [Required(ErrorMessage = "اكتب كلمة المرور الجديدة"), MinLength(8, ErrorMessage = "لازم تكون 8 أحرف على الأقل"), DataType(DataType.Password)] public string New { get; set; } = "";
    [Compare(nameof(New), ErrorMessage = "الكلمتين مش زي بعض"), DataType(DataType.Password)] public string Confirm { get; set; } = "";
}

/// <summary>المشترك بين تسجيل السائق والشركة.</summary>
public abstract class RegisterVm : IValidatableObject
{
    [Required(ErrorMessage = "اكتب رقم الهاتف")] public string Phone { get; set; } = "";
    [Required(ErrorMessage = "اختار المدينة")] public string City { get; set; } = "";
    [Required(ErrorMessage = "اكتب كلمة المرور"), StringLength(100, MinimumLength = 8, ErrorMessage = "لازم تكون 8 أحرف على الأقل")] public string Password { get; set; } = "";
    public bool AcceptTerms { get; set; }

    /// <summary>الملفات المرفوعة: اسم الخانة هو اسم نوع الوثيقة.</summary>
    public abstract DocumentType[] DocTypes { get; }

    public virtual IEnumerable<ValidationResult> Validate(ValidationContext _)
    {
        if (Hamoola.Models.Phone.Normalize(Phone) is null) yield return new("رقم الهاتف لازم يكون 9 أرقام ويبدأ بـ 77 أو 78 أو 79", [nameof(Phone)]);
        if (!Labels.Cities.Contains(City)) yield return new("اختار المدينة من القائمة", [nameof(City)]);
        if (!AcceptTerms) yield return new("لازم توافق على الشروط عشان نكمّل", [nameof(AcceptTerms)]);
    }
}

public class DriverRegisterVm : RegisterVm
{
    [Required(ErrorMessage = "اكتب اسمك"), StringLength(120, MinimumLength = 2, ErrorMessage = "الاسم بين حرفين و 120 حرف")] public string FullName { get; set; } = "";
    [Required(ErrorMessage = "اكتب الرقم الوطني")] public string NationalId { get; set; } = "";
    [Required(ErrorMessage = "اختار نوع الشاحنة"), EnumDataType(typeof(TruckType), ErrorMessage = "اختار نوع الشاحنة")] public TruckType? TruckType { get; set; }
    [Required(ErrorMessage = "اختار الشركة المصنّعة")] public string Make { get; set; } = "";
    [Required(ErrorMessage = "اكتب الموديل"), StringLength(60, ErrorMessage = "الموديل أطول من 60 حرف")] public string TruckModel { get; set; } = "";
    [Required(ErrorMessage = "اكتب سنة الصنع")] public int? Year { get; set; }
    [Required(ErrorMessage = "اكتب الحمولة بالطن"), Range(typeof(decimal), "0.5", "100", ErrorMessage = "الحمولة بين نص طن و 100 طن")] public decimal? MaxTons { get; set; }
    [Required(ErrorMessage = "اكتب رقم اللوحة"), StringLength(20, MinimumLength = 3, ErrorMessage = "رقم اللوحة مش صحيح")] public string Plate { get; set; } = "";

    public override DocumentType[] DocTypes => Labels.DriverDocs;

    public override IEnumerable<ValidationResult> Validate(ValidationContext c)
    {
        foreach (var r in base.Validate(c)) yield return r;
        if (Hamoola.Models.Phone.Digits(NationalId).Length != 10) yield return new("الرقم الوطني لازم يكون 10 أرقام", [nameof(NationalId)]);
        if (Year < 1980 || Year > Clock.Today.Year + 1) yield return new("اكتب سنة صحيحة", [nameof(Year)]);
        if (!Labels.Makes.Contains(Make)) yield return new("اختار الشركة من القائمة", [nameof(Make)]);
    }
}

public class CompanyRegisterVm : RegisterVm
{
    [Required(ErrorMessage = "اكتب اسم الشركة"), StringLength(150, MinimumLength = 2, ErrorMessage = "اسم الشركة بين حرفين و 150 حرف")] public string CompanyName { get; set; } = "";
    [Required(ErrorMessage = "اكتب رقم السجل"), StringLength(30, MinimumLength = 3, ErrorMessage = "رقم السجل مش صحيح")] public string CommercialReg { get; set; } = "";
    [Required(ErrorMessage = "اكتب اسم المسؤول"), StringLength(120, MinimumLength = 2, ErrorMessage = "الاسم بين حرفين و 120 حرف")] public string ContactName { get; set; } = "";
    public List<string> Goods { get; set; } = [];
    public List<string> Destinations { get; set; } = [];
    public bool NeedsCooling { get; set; }
    [Required(ErrorMessage = "اختار عدد الشحنات")] public string MonthlyVolume { get; set; } = "";
    [Required(ErrorMessage = "اكتب موقع التحميل"), StringLength(200, ErrorMessage = "الموقع أطول من 200 حرف")] public string LoadingLocation { get; set; } = "";

    public override DocumentType[] DocTypes => Labels.CompanyDocs;

    public override IEnumerable<ValidationResult> Validate(ValidationContext c)
    {
        foreach (var r in base.Validate(c)) yield return r;
        if (Goods.Count == 0 || Goods.Except(Labels.Goods).Any()) yield return new("اختار نوع بضاعة واحد على الأقل", [nameof(Goods)]);
        var regions = Enum.GetValues<Region>().Select(x => x.Ar());
        if (Destinations.Count == 0 || Destinations.Except(regions).Any()) yield return new("اختار وجهة وحدة على الأقل", [nameof(Destinations)]);
        if (!Labels.Volumes.Contains(MonthlyVolume)) yield return new("اختار عدد الشحنات", [nameof(MonthlyVolume)]);
    }
}
