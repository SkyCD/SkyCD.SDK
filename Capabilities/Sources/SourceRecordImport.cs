using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>A batch of generic, nonsecret source records targeting one catalog.</summary>
/// <param name="CatalogPath">Expected catalog path the host must check to guard against catalog switches.</param>
/// <param name="SourceId">Stable source identifier used with the catalog and record identifier for host deduplication.</param>
/// <param name="CatalogParentId">Virtual parent identifier, or null for the catalog root.</param>
/// <param name="DestinationFolder">Physical root under which the host must validate every supplied file path, including resolved links.</param>
/// <param name="Records">Records to import without purchase-specific contracts or secrets.</param>
public sealed record SourceRecordImport(
    string CatalogPath,
    string SourceId,
    string? CatalogParentId,
    string DestinationFolder,
    IReadOnlyList<SourceRecord> Records);
