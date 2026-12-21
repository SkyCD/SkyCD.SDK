using SkyCD.SDK.Catalog.Items;

namespace SkyCD.SDK.Catalog.Contributions.Decorations;

/// <summary>
/// A visual decoration contributed by a feature plugin. The host displays the badge for catalog items
/// for which <see cref="IsSupported"/> returns true.
/// </summary>
public interface ICatalogItemDecoration
{
    /// <summary>Determines whether the decoration applies to the given catalog item.</summary>
    bool IsSupported(CatalogItem entry);

    /// <summary>The optional text displayed on the badge.</summary>
    string? BadgeText { get; }

    /// <summary>The optional icon displayed on the badge.</summary>
    string? BadgeIcon { get; }

    /// <summary>The optional tooltip for the decoration.</summary>
    string? Tooltip { get; }

    /// <summary>Whether the decoration draws attention to the catalog item.</summary>
    bool Attention { get; }
}
