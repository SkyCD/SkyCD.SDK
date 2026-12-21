namespace SkyCD.SDK.Database.Catalog.Processing.Metadata.Gathering;

/// <summary>The successful outcome or intentional skip of one gatherer invocation. Failures are reported through exceptions.</summary>
public sealed record MetadataGatheringResult(string SourceId, string? SourceUrl)
{
    /// <summary>Whether the gatherer declined the input after inspecting it.</summary>
    public bool Skipped { get; private init; }

    /// <summary>Declines an input without reporting an error or publishing fields.</summary>
    public static MetadataGatheringResult Skip(string sourceId, string? sourceUrl = null) =>
        new(sourceId, sourceUrl) { Skipped = true };

    /// <summary>Creates a successful result.</summary>
    public static MetadataGatheringResult Success(string sourceId, string? sourceUrl = null) =>
        new(sourceId, sourceUrl);
}
