namespace SkyCD.SDK.FileFormats.DataLoss.Entries;

/// <summary>
/// Stable per-entry field identifiers used as <see cref="FileFormatDataLossItem.Name"/>
/// inside the <see cref="FileFormatDataLossCategories.Entries"/> category.
/// </summary>
public static class FileFormatDataLossFields
{
    /// <summary>Entry identifiers.</summary>
    public const string Id = "id";

    /// <summary>Entry parent relationships.</summary>
    public const string ParentId = "parentId";

    /// <summary>Entry kinds.</summary>
    public const string Kind = "kind";

    /// <summary>Entry sizes in bytes.</summary>
    public const string Size = "size";

    /// <summary>Names changed by Windows-1252 encoding.</summary>
    public const string Windows1252Names = "windows1252Names";

    /// <summary>Network entry kinds that cannot be reliably retained.</summary>
    public const string LegacyNetworkKinds = "legacyNetworkKinds";

    /// <summary>Entry sizes that cannot be stored at their original precision.</summary>
    public const string SizePrecision = "sizePrecision";

    /// <summary>Stored folder sizes that cannot be retained.</summary>
    public const string LegacyDirectorySizes = "legacyDirectorySizes";

    /// <summary>Names changed by legacy path syntax.</summary>
    public const string LegacyReservedPathSyntax = "legacyReservedPathSyntax";

    /// <summary>Whether the contents have been scanned completely.</summary>
    public const string ContentsState = "contentsState";

    /// <summary>Assigned statuses.</summary>
    public const string Status = "status";

    /// <summary>Custom entry properties. Property keys use the <see cref="PropertyKeyPrefix"/> prefix.</summary>
    public const string Properties = "properties";

    /// <summary>Prefix used for a concrete property key item name.</summary>
    public const string PropertyKeyPrefix = "property:";
}
