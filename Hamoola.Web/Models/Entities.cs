using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.Models;

/// <summary>أي حدا إله حساب: سائق أو شركة أو مدير. اسم الدخول هو رقم الهاتف.</summary>
public class AppUser : IdentityUser<int>
{
    [MaxLength(120)] public string FullName { get; set; } = "";
    [MaxLength(40)] public string City { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    public DriverProfile? Driver { get; set; }
    public CompanyProfile? Company { get; set; }
    public List<Document> Documents { get; set; } = [];
}

public class DriverProfile
{
    [Key] public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
    [MaxLength(10)] public string NationalId { get; set; } = "";
    public VerificationStatus Status { get; set; }
    public Truck Truck { get; set; } = null!;
}

public class Truck
{
    public int Id { get; set; }
    public int DriverId { get; set; }
    public DriverProfile Driver { get; set; } = null!;
    public TruckType Type { get; set; }
    [MaxLength(40)] public string Make { get; set; } = "";
    [MaxLength(60)] public string Model { get; set; } = "";
    public int Year { get; set; }
    [Precision(6, 2)] public decimal MaxTons { get; set; }
    [MaxLength(20)] public string Plate { get; set; } = "";
}

public class CompanyProfile
{
    [Key] public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
    [MaxLength(150)] public string CompanyName { get; set; } = "";
    [MaxLength(30)] public string CommercialReg { get; set; } = "";
    [MaxLength(300)] public string GoodsTypes { get; set; } = "";
    [MaxLength(200)] public string Destinations { get; set; } = "";
    public bool NeedsCooling { get; set; }
    [MaxLength(20)] public string MonthlyVolume { get; set; } = "";
    [MaxLength(200)] public string LoadingLocation { get; set; } = "";
    public VerificationStatus Status { get; set; }
    public List<Load> Loads { get; set; } = [];
}

public class Document
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public DocumentType Type { get; set; }
    [MaxLength(80)] public string StoredName { get; set; } = "";
    [MaxLength(200)] public string OriginalName { get; set; } = "";
    [MaxLength(60)] public string ContentType { get; set; } = "";
    public VerificationStatus Status { get; set; }
    [MaxLength(300)] public string? RejectReason { get; set; }
    public DateTime UploadedAt { get; set; }
}

public class Load
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public CompanyProfile Company { get; set; } = null!;
    [MaxLength(80)] public string FromCity { get; set; } = "";
    [MaxLength(80)] public string ToCity { get; set; } = "";
    public Region Region { get; set; }
    [MaxLength(60)] public string? BorderCrossing { get; set; }
    public int DistanceKm { get; set; }
    [MaxLength(100)] public string Goods { get; set; } = "";
    [Precision(6, 2)] public decimal Tons { get; set; }
    public TruckType TruckType { get; set; }
    public DateOnly LoadDate { get; set; }
    [Precision(10, 2)] public decimal PriceMin { get; set; }
    [Precision(10, 2)] public decimal PriceMax { get; set; }
    [MaxLength(400)] public string? Notes { get; set; }
    public LoadStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];

    public List<Bid> Bids { get; set; } = [];
    public Trip? Trip { get; set; }
}

public class Bid
{
    public int Id { get; set; }
    public int LoadId { get; set; }
    public Load Load { get; set; } = null!;
    public int DriverId { get; set; }
    public DriverProfile Driver { get; set; } = null!;
    [Precision(10, 2)] public decimal Amount { get; set; }
    [MaxLength(120)] public string? Note { get; set; }
    public BidStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}

public class Trip
{
    public int Id { get; set; }
    public int LoadId { get; set; }
    public Load Load { get; set; } = null!;
    public int DriverId { get; set; }
    public DriverProfile Driver { get; set; } = null!;
    [Precision(10, 2)] public decimal Price { get; set; }
    public TripStage Stage { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}

public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
    [MaxLength(300)] public string Text { get; set; } = "";
    [MaxLength(200)] public string? Link { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
