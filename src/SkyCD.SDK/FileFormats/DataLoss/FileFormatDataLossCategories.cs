namespace SkyCD.SDK.FileFormats.DataLoss;

/// <summary>Shared, localizable categories of catalog data loss or compatibility warnings.</summary>
public enum FileFormatDataLossCategories
{
    /// <summary>Catalog entries that cannot be represented.</summary>
    Entries,

    /// <summary>Custom catalog status definitions.</summary>
    Statuses,

    /// <summary>Catalog-level property values that the output format cannot preserve.</summary>
    CatalogMetadata,

    /// <summary>Entry identifiers.</summary>
    EntryIds,

    /// <summary>Entry parent relationships.</summary>
    EntryParentIds,

    /// <summary>Entry names.</summary>
    EntryNames,

    /// <summary>Entry kinds.</summary>
    EntryKinds,

    /// <summary>Entry sizes.</summary>
    EntrySizes,

    /// <summary>Entry statuses.</summary>
    EntryStatuses,

    /// <summary>Custom entry property values.</summary>
    EntryProperties,

    /// <summary>Entry contents states, such as incomplete or unscanned.</summary>
    EntryContentsStates,

    /// <summary>Entry property values that cannot be serialized because their typed data is malformed.</summary>
    MalformedEntryProperties,

    /// <summary>Catalog-level property values that cannot be serialized because their typed data is malformed.</summary>
    MalformedCatalogProperties,

    /// <summary>Data that can be saved but may be incompatible with other readers.</summary>
    CompatibilityWarnings
}
