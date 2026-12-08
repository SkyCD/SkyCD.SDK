using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>The outcome and provenance of one gatherer invocation.</summary>
public sealed record MetadataGatheringResult(string SourceId, string? SourceUrl, bool Succeeded,
    IReadOnlyDictionary<string, string> Facts, string? Error)
{
    /// <summary>Typed fields captured from a file, using the gatherer's declared file schema.</summary>
    public MediaExtractionResult? Extraction { get; init; }

    /// <summary>Typed fields and optional parts captured from a media root.</summary>
    public MediaTargetCapture? TargetCapture { get; init; }

    /// <summary>Whether the gatherer declined the input after inspecting it.</summary>
    public bool Skipped { get; private init; }

    /// <summary>Declines an input without reporting an error or publishing fields.</summary>
    public static MetadataGatheringResult Skip(string sourceId, string? sourceUrl = null) =>
        new(sourceId, sourceUrl, false, new Dictionary<string, string>(), null) { Skipped = true };

    /// <summary>Creates a successful result.</summary>
    public static MetadataGatheringResult Success(string sourceId, string? sourceUrl,
        IReadOnlyDictionary<string, string> facts) => new(sourceId, sourceUrl, true, facts, null);

    /// <summary>Creates a failed result.</summary>
    public static MetadataGatheringResult Failure(string sourceId, string? sourceUrl, string? error) =>
        new(sourceId, sourceUrl, false, new Dictionary<string, string>(), error);
}
