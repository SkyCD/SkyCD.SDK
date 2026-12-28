using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;

namespace SkyCD.SDK.UI.Toolbars;

/// <summary>Describes a plugin-provided toolbar button, its availability and execution.</summary>
public interface IToolbarButton
{
    /// <summary>Gets the stable command identifier used to persist the button's position.</summary>
    string CommandId { get; }

    /// <summary>Gets the localized button title.</summary>
    string Title { get; }

    /// <summary>Encoded PNG or monochrome SVG artwork. Toolbar contributions must provide a non-empty image.</summary>
    byte[] Icon => [];

    /// <summary>Gets an optional localized status-bar description.</summary>
    string? Description => null;

    /// <summary>Checks whether the button is enabled when no catalog items are selected.</summary>
    Task<bool> IsEnabledAsync(ICatalog activeCatalog) => IsEnabledAsync(activeCatalog, []);

    /// <summary>
    /// Checks availability when the selection changes or before execution.
    /// Implementations must be free of side effects.
    /// </summary>
    Task<bool> IsEnabledAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
        Task.FromResult(true);

    /// <summary>Checks visibility when no catalog items are selected.</summary>
    Task<bool> IsVisibleAsync(ICatalog activeCatalog) => IsVisibleAsync(activeCatalog, []);

    /// <summary>Checks whether the button should be displayed for the current catalog and selection.</summary>
    Task<bool> IsVisibleAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
        Task.FromResult(true);

    /// <summary>Executes this button when no catalog items are selected.</summary>
    Task ExecuteAsync(ICatalog activeCatalog, CancellationToken cancellationToken = default) =>
        ExecuteAsync(activeCatalog, [], cancellationToken);

    /// <summary>Executes this button with the current catalog and selection.</summary>
    Task ExecuteAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems,
        CancellationToken cancellationToken = default);
}
