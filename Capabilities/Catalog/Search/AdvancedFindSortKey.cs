namespace SkyCD.SDK.Capabilities.Catalog.Search;

/// <summary>Sort order for catalog search results.</summary>
public enum AdvancedFindSortKey
{
    /// <summary>Sort by full catalog path.</summary>
    FullPath,
    /// <summary>Sort by entry name.</summary>
    Name,
    /// <summary>Sort by entry size.</summary>
    Size,
    /// <summary>Sort by entry type.</summary>
    Type,
    /// <summary>Sort by entry status.</summary>
    Status
}
