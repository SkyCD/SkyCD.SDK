namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>A location assigned to an item, as described by its source catalog.</summary>
public sealed record ItemLocation
{
    /// <summary>The location identifier scoped to the source catalog.</summary>
    public string? SourceId { get; init; }

    /// <summary>The display name supplied by the source.</summary>
    public string? Name { get; init; }

    /// <summary>Whether the source describes a geographic location, if known.</summary>
    public bool? IsGeographic { get; init; }

    /// <summary>The street address.</summary>
    public string? Address { get; init; }

    /// <summary>The country code supplied by the source.</summary>
    public string? CountryCode { get; init; }

    /// <summary>The city or locality.</summary>
    public string? City { get; init; }

    /// <summary>The floor within the location.</summary>
    public string? Floor { get; init; }

    /// <summary>The unit within the location.</summary>
    public string? Unit { get; init; }

    /// <summary>The latitude in degrees, if known.</summary>
    public double? Latitude { get; init; }

    /// <summary>The longitude in degrees, if known.</summary>
    public double? Longitude { get; init; }
}
