using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>An item emitted while a catalog file is being read.</summary>
public abstract record CatalogFileItem
{
    private CatalogFileItem()
    {
    }

    /// <summary>A record in the catalog hierarchy.</summary>
    /// <param name="Value">The decoded record.</param>
    public sealed record Entry(CatalogRecord Value) : CatalogFileItem;

    /// <summary>Catalog-wide data that can occur before or after entries in a file.</summary>
    /// <param name="Value">The decoded section.</param>
    public sealed record Section(CatalogFileSection Value) : CatalogFileItem;
}
