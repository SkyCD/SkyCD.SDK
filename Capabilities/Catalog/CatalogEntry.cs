using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// A framework-neutral read model of one catalog entry. It is deliberately independent of the host
/// persistence type so feature plugins can read, decorate, project and search entries without
/// referencing <c>SkyCD.Documents</c>.
/// </summary>
public sealed record CatalogEntry(
    string Id,
    string Name,
    string Path,
    string? ParentId,
    CatalogEntryKind Kind,
    long Size,
    IReadOnlyDictionary<string, string> Properties);
