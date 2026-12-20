namespace SkyCD.SDK.Models;

/// <summary>Provides access to an item in a catalog.</summary>
public interface ICatalogItem : ICatalogObject
{
    /// <summary>Gets the item name.</summary>
    string Name { get; }

    /// <summary>Gets the item kind.</summary>
    CatalogItemKind Kind { get; }

    /// <summary>Gets the virtual path of the item.</summary>
    string? Path { get; }

    /// <summary>Gets the parent item ID, or null for a root-level item.</summary>
    string? ParentId { get; }

    /// <summary>Gets the entry size in bytes.</summary>
    long Size { get; }

    /// <summary>Gets the number of children reported by the catalog or original source.</summary>
    long ChildrenCount { get; }

    /// <summary>Gets whether the original contents have been fully enumerated.</summary>
    CatalogItemContentsState ContentsState { get; }

    /// <summary>Gets the catalog status assigned to the entry.</summary>
    string? Status { get; }

    /// <summary>Gets a legacy status name with no matching local definition.</summary>
    string? UnresolvedStatusName { get; }

    /// <summary>Gets the stable live source type assigned to a source folder.</summary>
    string? SourceType { get; }

    /// <summary>Gets an optional physical file produced by a live source and validated by SkyCD before import.</summary>
    string? SourceFilePath { get; }
}
