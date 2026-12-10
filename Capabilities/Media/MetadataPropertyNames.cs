using SkyCD.SDK.Capabilities.Properties;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Property names that identify values with catalog behavior.</summary>
public static class MetadataPropertyNames
{
    /// <summary>A display name the catalog may use in place of the file name.</summary>
    public const string PreferredName = KnownPropertyKeys.PreferredName;

    /// <summary>Catalog tags represented as text separated by commas or semicolons.</summary>
    public const string Tags = KnownPropertyKeys.Tags;

    /// <summary>An image the catalog may display as a preview.</summary>
    public const string Preview = KnownPropertyKeys.Preview;
}
