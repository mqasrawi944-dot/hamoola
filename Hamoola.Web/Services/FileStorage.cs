using Hamoola.Models;

namespace Hamoola.Services;

/// <summary>حفظ الوثائق برّا wwwroot، فما حدا بيوصلها إلا عن طريق FilesController وبصلاحية.</summary>
public class FileStorage(IConfiguration config, IWebHostEnvironment env)
{
    public const long MaxBytes = 5 * 1024 * 1024;
    readonly string _root = Path.GetFullPath(Path.Combine(env.ContentRootPath, config["Uploads:Path"] ?? "App_Data/uploads"));

    /// <summary>بنفحص محتوى الملف نفسه، مش اسمه، لأنه الاسم بينغش.</summary>
    static string? Detect(ReadOnlySpan<byte> h) =>
        h.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }) ? "image/jpeg"
        : h.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 }) ? "image/png"
        : h.Length >= 12 && h.StartsWith("RIFF"u8) && h.Slice(8, 4).SequenceEqual("WEBP"u8) ? "image/webp"
        : h.StartsWith("%PDF"u8) ? "application/pdf"
        : null;

    static async Task<string?> Detect(IFormFile f)
    {
        var buf = new byte[12];
        await using var s = f.OpenReadStream();
        var n = await s.ReadAtLeastAsync(buf, buf.Length, throwOnEndOfStream: false);
        return Detect(buf.AsSpan(0, n));
    }

    /// <returns>رسالة الخطأ، أو null إذا الملف سليم.</returns>
    public async Task<string?> Check(IFormFile f, bool imageOnly)
    {
        if (f.Length == 0) return "الملف فاضي.";
        if (f.Length > MaxBytes) return "حجم الملف أكبر من 5 ميجا.";
        var type = await Detect(f);
        if (type is null) return "الملف لازم يكون صورة (JPG, PNG, WEBP) أو PDF.";
        return imageOnly && type == "application/pdf" ? "هون لازم صورة، مش PDF." : null;
    }

    public async Task Fill(Document doc, IFormFile f)
    {
        var type = await Detect(f) ?? throw new InvalidOperationException("ملف مش مفحوص.");
        Directory.CreateDirectory(_root);
        doc.StoredName = Guid.NewGuid().ToString("N") + type switch { "image/jpeg" => ".jpg", "image/png" => ".png", "image/webp" => ".webp", _ => ".pdf" };
        doc.ContentType = type;
        var name = Path.GetFileName(f.FileName);
        doc.OriginalName = name.Length > 200 ? name[^200..] : name;
        doc.UploadedAt = DateTime.UtcNow;
        await using var target = File.Create(FullPath(doc.StoredName));
        await f.CopyToAsync(target);
    }

    public string FullPath(string storedName) => Path.Combine(_root, Path.GetFileName(storedName));

    public void Delete(string storedName)
    {
        var p = FullPath(storedName);
        if (File.Exists(p)) File.Delete(p);
    }

    public void CopyIn(string source, string storedName)
    {
        Directory.CreateDirectory(_root);
        File.Copy(source, FullPath(storedName), overwrite: true);
    }
}
