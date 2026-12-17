using System;

namespace SkyCD.SDK.Services;

/// <summary>Identifies a catalog and the repository bound to its working storage.</summary>
public interface ICatalog
{
    /// <summary>Gets the identity of this open catalog.</summary>
    Guid Id { get; }

    /// <summary>Gets the saved catalog path, if one is associated with this catalog.</summary>
    string? Path { get; }

    /// <summary>Gets whether the catalog was created as temporary working storage.</summary>
    bool IsTemporary { get; }

    /// <summary>Gets the repository for this catalog.</summary>
    ICatalogRepository Repository { get; }
}
