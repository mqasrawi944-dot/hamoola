using System.Globalization;

namespace Hamoola.Models;

/// <summary>أسماء الأدوار بالنظام.</summary>
public static class Roles
{
    public const string Driver = "Driver";
    public const string Company = "Company";
    public const string Owner = "Owner";
}

/// <summary>كل النصوص العربية والقوائم الثابتة بمكان واحد.</summary>
public static class Labels
{
    public static readonly string[] Cities = ["عمّان", "الزرقاء", "إربد", "المفرق", "البلقاء", "مادبا", "الكرك", "الطفيلة", "معان", "العقبة", "جرش", "عجلون"];
    public static readonly string[] Makes = ["مرسيدس", "فولفو", "سكانيا", "مان", "داف", "إيفيكو", "رينو", "هيونداي", "غير ذلك"];
    public static readonly string[] Goods = ["خضار وفواكه", "مواد غذائية", "مواشي", "أثاث", "مواد بناء", "مواد كيماوية", "بضائع عامة"];
    public static readonly string[] Volumes = ["1 – 3", "3 – 10", "10 – 30", "30+"];
    public static readonly string[] Crossings = ["معبر العمري", "معبر المدورة", "معبر الدرة", "معبر الكرامة", "معبر جابر", "ميناء العقبة"];

    public static readonly DocumentType[] DriverDocs =
        [DocumentType.PhotoPlate, DocumentType.PhotoFront, DocumentType.PhotoSide, DocumentType.PhotoBack, DocumentType.Selfie,
         DocumentType.IdCard, DocumentType.DrivingLicense, DocumentType.VehicleLicense, DocumentType.BorderPermit, DocumentType.Inspection];

    public static readonly DocumentType[] CompanyDocs =
        [DocumentType.CommercialRegister, DocumentType.TradeLicense, DocumentType.SignatoryId, DocumentType.Authorization, DocumentType.TaxNumber, DocumentType.Logo];

    public static bool IsRequired(this DocumentType t) => t is not (DocumentType.BorderPermit or DocumentType.Authorization or DocumentType.Logo);

    public static bool ImageOnly(this DocumentType t) => t is DocumentType.PhotoPlate or DocumentType.PhotoFront or DocumentType.PhotoSide or DocumentType.PhotoBack or DocumentType.Selfie or DocumentType.Logo;

    public static string Ar(this DocumentType t) => t switch
    {
        DocumentType.PhotoPlate => "صورة اللوحة",
        DocumentType.PhotoFront => "الشاحنة من الأمام",
        DocumentType.PhotoSide => "الشاحنة من الجنب",
        DocumentType.PhotoBack => "الشاحنة من الخلف",
        DocumentType.Selfie => "الصورة الشخصية",
        DocumentType.IdCard => "الهوية الشخصية",
        DocumentType.DrivingLicense => "رخصة القيادة",
        DocumentType.VehicleLicense => "رخصة المركبة",
        DocumentType.BorderPermit => "تصاريح العبور الدولية",
        DocumentType.Inspection => "الفحص الفني / التأمين",
        DocumentType.CommercialRegister => "شهادة السجل التجاري",
        DocumentType.TradeLicense => "رخصة المهن",
        DocumentType.SignatoryId => "هوية المفوّض بالتوقيع",
        DocumentType.Authorization => "كتاب تفويض",
        DocumentType.TaxNumber => "الرقم الضريبي",
        DocumentType.Logo => "شعار الشركة",
        _ => t.ToString()
    };

    public static string Ar(this TruckType t) => t switch
    {
        TruckType.Refrigerated => "برّاد",
        TruckType.Flatbed => "مسطّح",
        TruckType.Curtain => "ستارة",
        TruckType.Box => "صندوق مغلق",
        TruckType.Tipper => "قلّاب",
        _ => t.ToString()
    };

    public static string Ar(this Region r) => r switch
    {
        Region.Jordan => "داخل الأردن",
        Region.SaudiArabia => "السعودية",
        Region.Iraq => "العراق",
        Region.Gulf => "الخليج",
        Region.Europe => "أوروبا",
        _ => r.ToString()
    };

    public static string Ar(this VerificationStatus s) => s switch
    {
        VerificationStatus.Approved => "موثّق",
        VerificationStatus.Rejected => "مرفوض",
        _ => "قيد المراجعة"
    };

    public static string Ar(this LoadStatus s) => s switch
    {
        LoadStatus.Open => "بتستقبل عروض",
        LoadStatus.Assigned => "مع سائق",
        LoadStatus.Delivered => "تم التسليم",
        _ => "ملغية"
    };

    public static string Ar(this BidStatus s) => s switch
    {
        BidStatus.Pending => "بانتظار الرد",
        BidStatus.Accepted => "مقبول",
        BidStatus.Rejected => "ما زبط",
        _ => "مسحوب"
    };

    /// <summary>لون الشارة: g أخضر، y أصفر، r أحمر.</summary>
    public static string Pill(this VerificationStatus s) => s switch { VerificationStatus.Approved => "g", VerificationStatus.Rejected => "r", _ => "y" };
    public static string Pill(this LoadStatus s) => s switch { LoadStatus.Open => "y", LoadStatus.Cancelled => "r", _ => "g" };
    public static string Pill(this BidStatus s) => s switch { BidStatus.Accepted => "g", BidStatus.Pending => "y", BidStatus.Rejected => "r", _ => "" };

    public static string Ar(this TripStage s, Load l) => s switch
    {
        TripStage.Booked => "محجوزة",
        TripStage.HeadingToPickup => "رايح يحمّل",
        TripStage.Loaded => "حمّل من " + l.FromCity,
        TripStage.AtBorder => l.BorderCrossing ?? "على المعبر",
        _ => "وصل " + l.ToCity
    };

    static readonly CultureInfo Arabic = MakeArabic();
    static CultureInfo MakeArabic()
    {
        var c = (CultureInfo)CultureInfo.GetCultureInfo("ar-JO").Clone();
        c.DateTimeFormat.Calendar = new GregorianCalendar();
        return c;
    }

    public static string Money(this decimal v) => v.ToString("#,0.##", CultureInfo.InvariantCulture) + " د.أ";
    public static string Num(this decimal v) => v.ToString("#,0.##", CultureInfo.InvariantCulture);
    public static string Num(this int v) => v.ToString("#,0", CultureInfo.InvariantCulture);

    public static string Day(this DateOnly d)
    {
        var diff = d.DayNumber - Clock.Today.DayNumber;
        return diff switch { 0 => "اليوم", 1 => "بكرة", -1 => "مبارح", _ => $"{d.ToString("dddd", Arabic)}، {d.Day} {d.ToString("MMMM", Arabic)}" };
    }

    public static string Ago(this DateTime utc)
    {
        var s = DateTime.UtcNow - utc;
        if (s.TotalMinutes < 1) return "هلأ";
        if (s.TotalHours < 1) return "قبل " + Count((int)s.TotalMinutes, "دقيقة", "دقيقتين", "دقائق");
        if (s.TotalDays < 1) return "قبل " + Count((int)s.TotalHours, "ساعة", "ساعتين", "ساعات");
        return DateOnly.FromDateTime(Clock.ToJordan(utc)).Day();
    }

    static string Count(int n, string one, string two, string few) => n switch { 1 => one, 2 => two, <= 10 => $"{n} {few}", _ => $"{n} {one}" };

    public static string BidsText(int n) => n switch { 0 => "بدون عروض", 1 => "عرض واحد", 2 => "عرضين", <= 10 => $"{n} عروض", _ => $"{n} عرض" };
    public static string LoadsText(int n) => n switch { 0 => "ما في حمولات", 1 => "حمولة وحدة", 2 => "حمولتين", <= 10 => $"{n} حمولات", _ => $"{n} حمولة" };
}

/// <summary>توقيت الأردن ثابت UTC+3.</summary>
public static class Clock
{
    public static DateTime ToJordan(DateTime utc) => utc.AddHours(3);
    public static DateOnly Today => DateOnly.FromDateTime(ToJordan(DateTime.UtcNow));
}

/// <summary>توحيد أرقام الهواتف الأردنية: 0791234567 و +962791234567 كلهم بيصيروا 791234567.</summary>
public static class Phone
{
    public static string? Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        var d = Digits(input);
        if (d.StartsWith("00962")) d = d[5..];
        else if (d.StartsWith("962")) d = d[3..];
        if (d.StartsWith('0')) d = d[1..];
        return d.Length == 9 && d[0] == '7' && (d[1] is '7' or '8' or '9') ? d : null;
    }

    /// <summary>بتاخذ الأرقام بس، وبتحوّل الأرقام العربية ٠-٩ لإنجليزية.</summary>
    public static string Digits(string s) =>
        string.Concat(s.Where(char.IsDigit).Select(c => (char)('0' + (int)char.GetNumericValue(c))));
}
