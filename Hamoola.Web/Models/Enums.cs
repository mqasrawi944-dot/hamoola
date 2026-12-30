namespace Hamoola.Models;

public enum VerificationStatus { Pending, Approved, Rejected }

public enum TruckType { Refrigerated, Flatbed, Curtain, Box, Tipper }

public enum Region { Jordan, SaudiArabia, Iraq, Gulf, Europe }

public enum LoadStatus { Open, Assigned, Delivered, Cancelled }

public enum BidStatus { Pending, Accepted, Rejected, Withdrawn }

/// <summary>مراحل الرحلة بالترتيب.</summary>
public enum TripStage { Booked, HeadingToPickup, Loaded, AtBorder, Delivered }

public enum DocumentType
{
    // السائق
    PhotoPlate, PhotoFront, PhotoSide, PhotoBack,
    Selfie, IdCard, DrivingLicense, VehicleLicense, BorderPermit, Inspection,
    // الشركة
    CommercialRegister = 20, TradeLicense, SignatoryId, Authorization, TaxNumber, Logo
}
