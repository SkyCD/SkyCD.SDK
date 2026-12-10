namespace SkyCD.SDK.Capabilities.Properties;

/// <summary>Stable keys for properties shared between catalog and metadata capabilities.</summary>
public static class KnownPropertyKeys
{
    /// <summary>A catalog comment.</summary>
    public const string Comment = "Comment";

    /// <summary>A catalog description.</summary>
    public const string Description = "Description";

    /// <summary>A normalized one-to-five star rating.</summary>
    public const string Rating = "Rating";

    /// <summary>Catalog tags stored as delimited text.</summary>
    public const string Tags = "skycd.tags";

    /// <summary>The identifier of a catalog location assignment.</summary>
    public const string LocationId = "LocationId";

    /// <summary>A physical location imported from a source format.</summary>
    public const string PhysicalLocation = "PhysicalLocation";

    /// <summary>A storage location imported from a ZDC catalog.</summary>
    public const string ZdcStorageLocation = "ZdcStorageLocation";

    /// <summary>The location name stored in SkyCD interchange records.</summary>
    public const string LocationName = "skycd.location_name";
}
