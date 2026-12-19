namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Neutral classification of a catalog entry, mapped from the host document type.</summary>
public enum CatalogEntryKind
{
    /// <summary>A directory entry.</summary>
    Folder,

    /// <summary>A file entry.</summary>
    File,

    /// <summary>A storage volume entry.</summary>
    Volume,

    /// <summary>An entry that does not fit the other kinds.</summary>
    Other,

    /// <summary>A physical medium.</summary>
    Media
}
