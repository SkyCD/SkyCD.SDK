using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;

namespace SkyCD.SDK.UI.Menu;

/// <summary>Describes a plugin-provided menu command, its availability, visibility, and execution.</summary>
public interface IMenuItem
{
    /// <summary>Gets the stable command identifier.</summary>
    string CommandId { get; }

    /// <summary>Gets the localized menu title.</summary>
    string Title { get; }

    /// <summary>Encoded PNG or monochrome SVG artwork, or an empty array when no icon is provided.</summary>
    byte[] Icon => [];

    /// <summary>Gets whether the host should display <see cref="Icon"/> in the menu.</summary>
    /// <remarks>This setting does not affect toolbar placements.</remarks>
    bool ShowIconInMenu => true;

    /// <summary>Gets nested menu items displayed in a submenu under this item's localized title.</summary>
    /// <remarks>Children are placed under their parent in collection enumeration order, and may expose their own nested items.</remarks>
    IReadOnlyCollection<IMenuItem> Submenus => [];

    /// <summary>Gets an optional localized status-bar description.</summary>
    string? Description => null;

    /// <summary>Gets whether a separator should precede this item when it is visible.</summary>
    /// <remarks>The host omits leading, trailing and duplicate separators after evaluating visibility.</remarks>
    bool SeparatorBefore => false;

    /// <summary>Gets whether a separator should follow this item when it is visible.</summary>
    /// <remarks>The host omits leading, trailing and duplicate separators after evaluating visibility.</remarks>
    bool SeparatorAfter => false;

    /// <summary>Checks whether the menu item is enabled when no catalog items are selected.</summary>
    Task<bool> IsEnabledAsync(ICatalog activeCatalog) => IsEnabledAsync(activeCatalog, []);

    /// <summary>
    /// Checks availability when the selection changes, when the menu opens, or before execution.
    /// Implementations must be free of side effects.
    /// </summary>
    Task<bool> IsEnabledAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
        Task.FromResult(true);

    /// <summary>Checks whether the menu item is visible when no catalog items are selected.</summary>
    Task<bool> IsVisibleAsync(ICatalog activeCatalog) => IsVisibleAsync(activeCatalog, []);

    /// <summary>Checks whether the menu item should be displayed for the current catalog and selection.</summary>
    Task<bool> IsVisibleAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
        Task.FromResult(true);

    /// <summary>Executes this menu item when no catalog items are selected.</summary>
    Task ExecuteAsync(ICatalog activeCatalog, CancellationToken cancellationToken = default) =>
        ExecuteAsync(activeCatalog, [], cancellationToken);

    /// <summary>Executes this menu item with the current catalog and selection.</summary>
    /// <remarks>Submenu-only items may use the default implementation.</remarks>
    Task ExecuteAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems,
        CancellationToken cancellationToken = default) => Task.CompletedTask;
}
