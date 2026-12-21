namespace SkyCD.SDK.FileFormats.DataLoss;

/// <summary>
/// Stable category identifiers used by <see cref="FileFormatDataLossItem.Category"/>.
/// The host localizes known identifiers and falls back to the raw value.
/// </summary>
public static class FileFormatDataLossCategories
{
    /// <summary>Per-entry field loss such as status, size or custom properties.</summary>
    public const string Entries = "entries";

    /// <summary>Virtual collection definitions.</summary>
    public const string Collections = "collections";

    /// <summary>Custom status definitions.</summary>
    public const string Statuses = "statuses";

    /// <summary>Loan records contributed by a feature plugin.</summary>
    public const string Loans = "loans";

    /// <summary>Borrower or contact records contributed by a feature plugin.</summary>
    public const string Borrowers = "borrowers";

    /// <summary>User-defined scan exclusion rules.</summary>
    public const string ScanExclusions = "scanExclusions";

    /// <summary>User-added AI scan exclusion MIME types.</summary>
    public const string AiScanExclusions = "aiScanExclusions";

    /// <summary>Catalog-level properties that the output format cannot preserve.</summary>
    public const string CatalogMetadata = "catalogMetadata";
}
