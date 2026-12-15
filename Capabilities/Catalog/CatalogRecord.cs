using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>A record in a catalog snapshot, an import stream, or a live source mutation.</summary>
public sealed record CatalogRecord(string Id, string Name, CatalogRecordKind Kind)
{
    /// <summary>The virtual path of a record.</summary>
    /// <remarks>
    /// When a live source writes a record without a physical file, this may be a slash-separated path
    /// relative to the registered folder. Its last segment must match <see cref="Name"/>.
    /// </remarks>
    public string? Path { get; init; }

    /// <summary>The parent record ID, or null for a root-level record.</summary>
    /// <remarks>
    /// A root-level record may represent real catalog data; a null parent does not identify a
    /// synthetic record. A catalog can contain multiple root-level records. The host chooses
    /// the parent for live source mutations.
    /// </remarks>
    public string? ParentId { get; init; }

    /// <summary>The entry size in bytes.</summary>
    public long Size { get; init; }

    /// <summary>The number of children reported by the catalog or original source.</summary>
    public long ChildrenCount { get; init; }

    /// <summary>Whether the original contents have been fully enumerated.</summary>
    public CatalogRecordContentsState ContentsState { get; init; }

    /// <summary>The catalog status assigned to the entry.</summary>
    public string? Status { get; init; }

    /// <summary>A status name read from a legacy catalog that has no matching local definition.</summary>
    public string? UnresolvedStatusName { get; init; }

    /// <summary>The stable live source type assigned to a source folder.</summary>
    public string? SourceType { get; init; }

    /// <summary>An optional physical file produced by a live source and validated by SkyCD before import.</summary>
    public string? SourceFilePath { get; init; }

    /// <summary>The calling plugin's text properties, keyed by their local names.</summary>
    /// <remarks>Use the indexer in a catalog predicate or update selector. A missing property compares equal to null.</remarks>
    public IReadOnlyDictionary<string, string?> PluginProperties { get; init; } =
        System.Collections.ObjectModel.ReadOnlyDictionary<string, string?>.Empty;

    /// <summary>The persisted metadata and configuration values available to this operation.</summary>
    public IReadOnlyDictionary<string, object?> Properties { get; init; } =
        System.Collections.ObjectModel.ReadOnlyDictionary<string, object?>.Empty;
}
