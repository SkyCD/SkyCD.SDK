using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SkyCD.SDK.Capabilities.Catalog.Search;

/// <summary>A catalog value that can be filtered.</summary>
public enum AdvancedCatalogField
{
    /// <summary>Name,</summary>
    Name,
    /// <summary>FullPath,</summary>
    FullPath,
    /// <summary>Extension,</summary>
    Extension,
    /// <summary>DocumentType,</summary>
    DocumentType,
    /// <summary>SizeBytes,</summary>
    SizeBytes,
    /// <summary>Status,</summary>
    Status,
    /// <summary>CustomProperty,</summary>
    CustomProperty,
    /// <summary>Metadata,</summary>
    Metadata,
    /// <summary>Location,</summary>
    Location,

    /// <summary>
    /// A field contributed at runtime by a catalog feature plugin. The predicate's
    /// <see cref="AdvancedCatalogPredicate.Key"/> identifies the contribution.
    /// </summary>
    Contributed,

    /// <summary>Matches the catalog path and contributed search fields, as in whole-catalog Quick Find.</summary>
    QuickFind
}
