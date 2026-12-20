using System.Collections.Generic;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>
/// Context passed to menu command execution.
/// </summary>
public sealed class MenuCommandContext
{
    /// <summary>
    /// Gets the active catalog, or null when no catalog is open.
    /// </summary>
    public ICatalog? ActiveCatalog { get; init; }

    /// <summary>Gets the catalog items selected in the active pane.</summary>
    public IReadOnlyList<CatalogItem> Selection { get; init; } = [];

    /// <summary>
    /// Gets host actions that plugins are allowed to invoke.
    /// </summary>
    public IHostCommandApi? HostApi { get; init; }
}
