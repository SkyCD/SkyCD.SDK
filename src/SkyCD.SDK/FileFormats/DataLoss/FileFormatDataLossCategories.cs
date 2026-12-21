namespace SkyCD.SDK.FileFormats.DataLoss;

/// <summary>Fixed, localizable categories of data loss or compatibility warnings reported by a file writer.</summary>
public enum FileFormatDataLossCategories
{
    /// <summary>Catalog entries that cannot be represented.</summary>
    Entries,

    /// <summary>Virtual collection definitions.</summary>
    Collections,

    /// <summary>Custom status definitions.</summary>
    Statuses,

    /// <summary>Loan records contributed by a feature plugin.</summary>
    Loans,

    /// <summary>Borrower or contact records contributed by a feature plugin.</summary>
    Borrowers,

    /// <summary>User-defined scan exclusion rules.</summary>
    ScanExclusions,

    /// <summary>User-defined AI scan exclusion MIME types.</summary>
    AiScanExclusions,

    /// <summary>Catalog-level property values that the output format cannot preserve.</summary>
    CatalogMetadata,

    /// <summary>Entry identifiers.</summary>
    EntryIds,

    /// <summary>Entry parent relationships.</summary>
    EntryParentIds,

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

    /// <summary>Entry names changed by Windows-1252 encoding.</summary>
    Windows1252Names,

    /// <summary>Network entry kinds that cannot be retained in a legacy format.</summary>
    LegacyNetworkKinds,

    /// <summary>Stored directory sizes that cannot be retained.</summary>
    LegacyDirectorySizes,

    /// <summary>Entry sizes stored at reduced precision.</summary>
    SizePrecision,

    /// <summary>Entry names changed by legacy path syntax.</summary>
    LegacyReservedPathSyntax,

    /// <summary>Entries merged because their path capitalization differs.</summary>
    PathCaseCollisions,

    /// <summary>Entries merged because their paths normalize to the same value.</summary>
    NormalizedPathCollisions,

    /// <summary>File paths also required as folders.</summary>
    FileFolderConflicts,

    /// <summary>Entries with a whitespace-only ancestor name that cannot be retained.</summary>
    BlankAncestorPaths,

    /// <summary>Paths changed because names resemble legacy size prefixes.</summary>
    SizeShapedPaths,

    /// <summary>Entry properties whose names collide under the output format's naming rules.</summary>
    PropertyNameCollisions,

    /// <summary>Entry properties with names incompatible with older readers.</summary>
    PropertyNameOlderReaderCompatibility,

    /// <summary>Entries for which compatibility with older readers could not be checked.</summary>
    PropertyNameOlderReaderCompatibilityUnchecked,

    /// <summary>Entry property values that cannot be serialized because their typed data is malformed.</summary>
    MalformedEntryProperties,

    /// <summary>Catalog-level property values that cannot be serialized because their typed data is malformed.</summary>
    MalformedCatalogProperties,

    /// <summary>Other data that cannot be represented by the output format.</summary>
    Other
}
