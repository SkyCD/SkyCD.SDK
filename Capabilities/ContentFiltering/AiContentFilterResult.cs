namespace SkyCD.SDK.Capabilities.ContentFiltering;

/// <summary>Verdict for one evaluated file. Excluded files are skipped while adding or scanning.</summary>
public sealed record AiContentFilterResult(bool IsExcluded, string? Reason)
{
    /// <summary>Creates a verdict that keeps the file.</summary>
    public static AiContentFilterResult Included(string? reason = null) => new(false, reason);

    /// <summary>Creates a verdict that skips the file.</summary>
    public static AiContentFilterResult Excluded(string reason) => new(true, reason);
}
