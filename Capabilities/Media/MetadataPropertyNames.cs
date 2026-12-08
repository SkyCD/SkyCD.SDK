namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Property names that identify values with catalog behavior.</summary>
public static class MetadataPropertyNames
{
    /// <summary>A display name the catalog may use in place of the file name.</summary>
    public const string PreferredName = "skycd.preferred_name";

    /// <summary>Catalog tags represented as text separated by commas or semicolons.</summary>
    public const string Tags = "skycd.tags";

    /// <summary>An image the catalog may display as a preview.</summary>
    public const string Preview = "skycd.preview";
}
