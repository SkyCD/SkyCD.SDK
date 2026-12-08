using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Indexing;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>The outcome and provenance of one gatherer invocation.</summary>
public sealed record MetadataGatheringResult(string SourceId, string? SourceUrl, bool Succeeded,
    IReadOnlyDictionary<string, string> Facts, string? Error)
{
    /// <summary>Whether the input was outside this gatherer's supported inputs.</summary>
    public bool Skipped { get; init; }

    /// <summary>Typed fields captured from a file, using the gatherer's declared file schema.</summary>
    public MediaExtractionResult? Extraction { get; init; }

    /// <summary>Typed fields and optional parts captured from a media root.</summary>
    public MediaTargetCapture? TargetCapture { get; init; }

    /// <summary>Extra sources to index. The host disposes the set after processing them.</summary>
    public IndexWorkItemSet? IndexWorkItems { get; init; }

    /// <summary>Creates a successful result.</summary>
    public static MetadataGatheringResult Success(string sourceId, string? sourceUrl,
        IReadOnlyDictionary<string, string> facts) => new(sourceId, sourceUrl, true, facts, null);

    /// <summary>Skips an unsupported input without recording a failure.</summary>
    public static MetadataGatheringResult Skip(string sourceId) =>
        new(sourceId, null, true, new Dictionary<string, string>(), null) { Skipped = true };

    /// <summary>Creates a failed result.</summary>
    public static MetadataGatheringResult Failure(string sourceId, string? sourceUrl, string? error) =>
        new(sourceId, sourceUrl, false, new Dictionary<string, string>(), error);
}
