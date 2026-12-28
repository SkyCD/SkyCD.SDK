using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.UI.Menu;
using SkyCD.SDK.UI.Toolbars;

namespace SkyCD.SDK.UI;

/// <summary>A command that can be contributed to a menu, a toolbar, or both.</summary>
public interface IUserInterfaceCommand : IPositionedMenuItem, IToolbarButton
{
    /// <summary>Gets required encoded PNG or monochrome SVG artwork for the toolbar.</summary>
    /// <remarks>Implement <see cref="IMenuItem.Icon"/> to also provide artwork for the menu.</remarks>
    byte[] ToolbarIcon { get; }

    byte[] IMenuItem.Icon => [];
    string IToolbarButton.CommandId => ((IMenuItem)this).CommandId;
    string? IToolbarButton.Description => ((IMenuItem)this).Description;
    byte[] IToolbarButton.Icon => ToolbarIcon;
    string IToolbarButton.Title => ((IMenuItem)this).Title;

    /// <summary>Executes this command when no catalog items are selected.</summary>
    new Task ExecuteAsync(ICatalog activeCatalog, CancellationToken cancellationToken = default) =>
        ExecuteAsync(activeCatalog, [], cancellationToken);

    /// <summary>Executes this command with the current catalog and selection.</summary>
    new Task ExecuteAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems,
        CancellationToken cancellationToken = default);

    /// <summary>Checks availability when no catalog items are selected.</summary>
    new Task<bool> IsEnabledAsync(ICatalog activeCatalog) => IsEnabledAsync(activeCatalog, []);

    /// <summary>Checks availability without side effects.</summary>
    new Task<bool> IsEnabledAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
        Task.FromResult(true);

    /// <summary>Checks visibility when no catalog items are selected.</summary>
    new Task<bool> IsVisibleAsync(ICatalog activeCatalog) => IsVisibleAsync(activeCatalog, []);

    /// <summary>Checks whether the command should be displayed for the current catalog and selection.</summary>
    new Task<bool> IsVisibleAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
        Task.FromResult(true);

    Task IMenuItem.ExecuteAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems,
        CancellationToken cancellationToken) => ExecuteAsync(activeCatalog, selectedCatalogItems, cancellationToken);

    Task IToolbarButton.ExecuteAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems,
        CancellationToken cancellationToken) => ExecuteAsync(activeCatalog, selectedCatalogItems, cancellationToken);

    Task<bool> IMenuItem.IsEnabledAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
        IsEnabledAsync(activeCatalog, selectedCatalogItems);

    Task<bool> IToolbarButton.IsEnabledAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
        ((IMenuItem)this).IsEnabledAsync(activeCatalog, selectedCatalogItems);

    Task<bool> IMenuItem.IsVisibleAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
        IsVisibleAsync(activeCatalog, selectedCatalogItems);

    Task<bool> IToolbarButton.IsVisibleAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
        ((IMenuItem)this).IsVisibleAsync(activeCatalog, selectedCatalogItems);
}
