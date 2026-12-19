namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>The persisted kind of a catalog item.</summary>
public enum CatalogItemKind
{
    /// <summary>A file.</summary>
    File,
    /// <summary>A physical medium.</summary>
    Media,
    /// <summary>A folder.</summary>
    Folder,
    /// <summary>A network folder.</summary>
    NetworkFolder,
    /// <summary>A network resource.</summary>
    NetworkResource
}
