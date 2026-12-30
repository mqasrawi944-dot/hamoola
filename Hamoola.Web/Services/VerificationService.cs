using Hamoola.Data;
using Hamoola.Models;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.Services;

/// <summary>توثيق الحسابات. حالة الحساب بتنحسب لحالها من حالة وثائقه المطلوبة.</summary>
public class VerificationService(AppDbContext db, FileStorage files, MarketService market)
{
    Task<AppUser?> LoadUser(int userId) => db.Users.Include(u => u.Documents).Include(u => u.Driver).Include(u => u.Company).SingleOrDefaultAsync(u => u.Id == userId);

    static void Recalculate(AppUser u)
    {
        var required = (u.Driver is not null ? Labels.DriverDocs : Labels.CompanyDocs).Where(t => t.IsRequired()).ToArray();
        var docs = u.Documents.Where(d => required.Contains(d.Type)).ToList();
        var status = docs.Any(d => d.Status == VerificationStatus.Rejected) ? VerificationStatus.Rejected
            : required.All(t => docs.Any(d => d.Type == t && d.Status == VerificationStatus.Approved)) ? VerificationStatus.Approved
            : VerificationStatus.Pending;
        if (u.Driver is not null) u.Driver.Status = status;
        if (u.Company is not null) u.Company.Status = status;
    }

    static VerificationStatus StatusOf(AppUser u) => u.Driver?.Status ?? u.Company!.Status;

    public async Task<Result> Review(int userId, int? docId, bool approve, string? reason)
    {
        var u = await LoadUser(userId);
        if (u is null || (u.Driver is null && u.Company is null)) return Result.Fail("الحساب مش موجود.");
        if (!approve && string.IsNullOrWhiteSpace(reason)) return Result.Fail("اكتب سبب الرفض عشان يعرف شو يصلّح.");

        var docs = docId is null ? u.Documents.Where(d => d.Status == VerificationStatus.Pending).ToList() : u.Documents.Where(d => d.Id == docId).ToList();
        if (docs.Count == 0) return Result.Fail("ما في وثائق بدها مراجعة.");

        var before = StatusOf(u);
        foreach (var d in docs)
        {
            d.Status = approve ? VerificationStatus.Approved : VerificationStatus.Rejected;
            d.RejectReason = approve ? null : reason!.Trim();
        }
        Recalculate(u);

        var link = u.Driver is not null ? "/Driver/Truck" : "/Company/Profile";
        if (!approve) market.Notify(u.Id, $"وثيقة بدها إعادة رفع: {docs[0].Type.Ar()}. السبب: {reason!.Trim()}", link);
        else if (before != VerificationStatus.Approved && StatusOf(u) == VerificationStatus.Approved)
            market.Notify(u.Id, "مبروك، حسابك صار موثّق!", link);
        await db.SaveChangesAsync();
        return Result.Success;
    }

    public async Task<Result> Replace(int userId, DocumentType type, IFormFile? file)
    {
        var u = await LoadUser(userId);
        if (u is null) return Result.Fail("الحساب مش موجود.");
        if (!(u.Driver is not null ? Labels.DriverDocs : Labels.CompanyDocs).Contains(type)) return Result.Fail("نوع الوثيقة غلط.");
        if (file is null) return Result.Fail("اختار ملف.");
        var error = await files.Check(file, type.ImageOnly());
        if (error is not null) return Result.Fail(error);

        var doc = u.Documents.SingleOrDefault(d => d.Type == type);
        var old = doc?.StoredName;
        if (doc is null) u.Documents.Add(doc = new Document { Type = type });
        await files.Fill(doc, file);
        doc.Status = VerificationStatus.Pending;
        doc.RejectReason = null;
        Recalculate(u);
        try { await db.SaveChangesAsync(); }
        catch { files.Delete(doc.StoredName); throw; }
        if (old is not null && !await db.Documents.AnyAsync(d => d.StoredName == old)) files.Delete(old);
        return Result.Success;
    }
}
