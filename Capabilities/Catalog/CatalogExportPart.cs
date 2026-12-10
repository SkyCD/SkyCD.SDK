using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Describes a standalone output file and the ordered snapshot records it contains.</summary>
/// <param name="FileName">The output file name without directory components.</param>
/// <param name="Records">The snapshot records in the order to use when supported by the format.</param>
public sealed record CatalogExportPart(string FileName, IReadOnlyList<CatalogRecord> Records);
