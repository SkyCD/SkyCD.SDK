using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Properties;

namespace SkyCD.SDK.Models;

/// <summary>An item in a catalog snapshot, an import stream, or a live source mutation.</summary>
public sealed record CatalogItem(string Id, string Name, CatalogItemKind Kind) : ICatalogObject
{
    private Func<CatalogItem, CancellationToken, Task>? saveAsync;

    /// <summary>The virtual path of an item.</summary>
    /// <remarks>
    /// When a live source writes an item without a physical file, this may be a slash-separated path
    /// relative to the registered folder. Its last segment must match <see cref="Name"/>.
    /// </remarks>
    public string? Path { get; init; }

    /// <summary>The parent item ID, or null for a root-level item.</summary>
    /// <remarks>
    /// A root-level item may represent real catalog data; a null parent does not identify a
    /// synthetic item. A catalog can contain multiple root-level items. Live source imports supply the source folder ID.
    /// </remarks>
    public string? ParentId { get; init; }

    /// <summary>The entry size in bytes.</summary>
    public long Size { get; init; }

    /// <summary>The number of children reported by the catalog or original source.</summary>
    public long ChildrenCount { get; init; }

    /// <summary>Whether the original contents have been fully enumerated.</summary>
    public CatalogItemContentsState ContentsState { get; init; }

    /// <summary>The catalog status assigned to the entry.</summary>
    public string? Status { get; init; }

    /// <summary>A status name read from a legacy catalog that has no matching local definition.</summary>
    public string? UnresolvedStatusName { get; init; }

    /// <summary>The stable live source type assigned to a source folder.</summary>
    public string? SourceType { get; init; }

    /// <summary>The source's original record identifier, when the item comes from a live source.</summary>
    public string? SourceRecordId { get; init; }

    /// <summary>Assigns catalog identity and parent to a source item with its original source record ID.</summary>
    public CatalogItem InSourceFolder(string pluginId, string folderId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pluginId);
        ArgumentException.ThrowIfNullOrWhiteSpace(folderId);
        var sourceId = SourceRecordId ?? Id;
        return this with
        {
            Id = GetSourceItemId(pluginId, folderId, sourceId),
            ParentId = folderId,
            SourceRecordId = sourceId
        };
    }

    /// <summary>Computes a stable catalog ID from a source record's plugin, folder and original ID.</summary>
    public static string GetSourceItemId(string pluginId, string folderId, string sourceRecordId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pluginId);
        ArgumentException.ThrowIfNullOrWhiteSpace(folderId);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceRecordId);
        var identity = $"4:live{pluginId.Length}:{pluginId}{folderId.Length}:{folderId}{sourceRecordId.Length}:{sourceRecordId}";
        return "source-" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(identity)));
    }

    /// <summary>An optional physical file produced by a live source and validated by SkyCD before import.</summary>
    public string? SourceFilePath { get; init; }

    /// <summary>The persisted metadata and configuration values available to this operation.</summary>
    public PropertiesCollection Properties { get; init; } = new();

    /// <summary>Persists property changes for this item.</summary>
    /// <remarks>The item must come from a writable host catalog.</remarks>
    public Task SaveAsync(CancellationToken cancellationToken = default)
    {
        var save = saveAsync ?? throw new NotSupportedException("The catalog item is not bound to a writable catalog.");
        return save(this, cancellationToken);
    }

    internal CatalogItem BindSave(Func<CatalogItem, CancellationToken, Task> saveAsync)
    {
        ArgumentNullException.ThrowIfNull(saveAsync);
        this.saveAsync = saveAsync;
        return this;
    }

    /// <inheritdoc/>
    public bool Equals(CatalogItem? other) =>
        other is not null &&
        string.Equals(Id, other.Id, StringComparison.Ordinal) &&
        string.Equals(Name, other.Name, StringComparison.Ordinal) &&
        Kind == other.Kind &&
        string.Equals(Path, other.Path, StringComparison.Ordinal) &&
        string.Equals(ParentId, other.ParentId, StringComparison.Ordinal) &&
        Size == other.Size &&
        ChildrenCount == other.ChildrenCount &&
        ContentsState == other.ContentsState &&
        string.Equals(Status, other.Status, StringComparison.Ordinal) &&
        string.Equals(UnresolvedStatusName, other.UnresolvedStatusName, StringComparison.Ordinal) &&
        string.Equals(SourceType, other.SourceType, StringComparison.Ordinal) &&
        string.Equals(SourceFilePath, other.SourceFilePath, StringComparison.Ordinal) &&
        string.Equals(SourceRecordId, other.SourceRecordId, StringComparison.Ordinal) &&
        EqualityComparer<PropertiesCollection>.Default.Equals(Properties, other.Properties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Id, StringComparer.Ordinal);
        hash.Add(Name, StringComparer.Ordinal);
        hash.Add(Kind);
        hash.Add(Path, StringComparer.Ordinal);
        hash.Add(ParentId, StringComparer.Ordinal);
        hash.Add(Size);
        hash.Add(ChildrenCount);
        hash.Add(ContentsState);
        hash.Add(Status, StringComparer.Ordinal);
        hash.Add(UnresolvedStatusName, StringComparer.Ordinal);
        hash.Add(SourceType, StringComparer.Ordinal);
        hash.Add(SourceFilePath, StringComparer.Ordinal);
        hash.Add(SourceRecordId, StringComparer.Ordinal);
        hash.Add(Properties);
        return hash.ToHashCode();
    }
}
