namespace SkyCD.SDK.Capabilities.Properties;

/// <summary>Stable keys for properties shared by catalog metadata readers and writers.</summary>
public static class KnownPropertyKeys
{
    /// <summary>A typed catalog item location.</summary>
    public const string ItemLocation = "skycd.item_location";

    /// <summary>A catalog comment.</summary>
    public const string Comment = "Comment";

    /// <summary>A catalog description.</summary>
    public const string Description = "Description";

    /// <summary>A normalized one-to-five star rating.</summary>
    public const string Rating = "Rating";

    /// <summary>Catalog tags stored as delimited text.</summary>
    public const string Tags = "skycd.tags";
}
