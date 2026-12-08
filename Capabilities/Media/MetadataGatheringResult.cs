namespace SkyCD.SDK.Capabilities.Media;

/// <summary>The outcome and provenance of one gatherer invocation.</summary>
public sealed record MetadataGatheringResult(string SourceId, string? SourceUrl, bool Succeeded, string? Error)
{
    /// <summary>Schema and optional parts for a media root. Root properties are written to the gathering dictionary.</summary>
    public MediaTargetCapture? TargetCapture { get; init; }

    /// <summary>Whether the gatherer declined the input after inspecting it.</summary>
    public bool Skipped { get; private init; }

    /// <summary>Declines an input without reporting an error or publishing fields.</summary>
    public static MetadataGatheringResult Skip(string sourceId, string? sourceUrl = null) =>
        new(sourceId, sourceUrl, false, null) { Skipped = true };

    /// <summary>Creates a successful result.</summary>
    public static MetadataGatheringResult Success(string sourceId, string? sourceUrl = null) =>
        new(sourceId, sourceUrl, true, null);

    /// <summary>Creates a failed result.</summary>
    public static MetadataGatheringResult Failure(string sourceId, string? sourceUrl, string? error) =>
        new(sourceId, sourceUrl, false, error);
}
