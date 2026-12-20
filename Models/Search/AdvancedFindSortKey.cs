namespace SkyCD.SDK.Models.Search;

/// <summary>Sort order for advanced-find results. Comparisons use stored values, never display strings.</summary>
public enum AdvancedFindSortKey
{
    /// <summary>Matches full path.</summary>
    FullPath,
    /// <summary>Matches name.</summary>
    Name,
    /// <summary>Matches size.</summary>
    Size,
    /// <summary>Matches type.</summary>
    Type,
    /// <summary>Matches status.</summary>
    Status
}
