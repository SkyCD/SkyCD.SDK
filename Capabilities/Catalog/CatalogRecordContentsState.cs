namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>How completely a record's contents were enumerated.</summary>
public enum CatalogRecordContentsState
{
    /// <summary>The contents are known.</summary>
    Known,
    /// <summary>The contents have not been scanned.</summary>
    NotScanned,
    /// <summary>The scan discovered only part of the contents.</summary>
    Incomplete
}
