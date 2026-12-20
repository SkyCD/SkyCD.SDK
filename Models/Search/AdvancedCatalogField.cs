namespace SkyCD.SDK.Models.Search;

/// <summary>Supported advanced catalog field values.</summary>
public enum AdvancedCatalogField
{
    /// <summary>Matches name.</summary>
    Name,
    /// <summary>Matches full path.</summary>
    FullPath,
    /// <summary>Matches extension.</summary>
    Extension,
    /// <summary>Matches document type.</summary>
    DocumentType,
    /// <summary>Matches size bytes.</summary>
    SizeBytes,
    /// <summary>Matches status.</summary>
    Status,
    /// <summary>Matches custom property.</summary>
    CustomProperty,
    /// <summary>Matches metadata.</summary>
    Metadata,

    /// <summary>
    /// A field contributed at runtime by a catalog feature plugin. The predicate's
    /// <see cref="AdvancedCatalogPredicate.Key"/> identifies the contribution.
    /// </summary>
    Contributed,

    /// <summary>Matches the catalog path and contributed search fields, as in whole-catalog Quick Find.</summary>
    QuickFind
}
