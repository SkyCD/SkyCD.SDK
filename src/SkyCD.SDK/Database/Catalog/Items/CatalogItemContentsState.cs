namespace SkyCD.SDK.Database.Catalog.Items;

/// <summary>How completely an item's contents were enumerated.</summary>
public enum CatalogItemContentsState
{
    /// <summary>The contents are known.</summary>
    Known,
    /// <summary>The contents have not been scanned.</summary>
    NotScanned,
    /// <summary>The scan discovered only part of the contents.</summary>
    Incomplete
}
