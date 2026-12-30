namespace Hamoola.Services;

/// <summary>نتيجة أي عملية: نجحت، أو فشلت ومعها السبب.</summary>
public record Result(bool Ok, string? Error = null)
{
    public static readonly Result Success = new(true);
    public static Result Fail(string error) => new(false, error);
}
