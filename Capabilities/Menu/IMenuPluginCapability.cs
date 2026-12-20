using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>Capability contract for plugins that contribute host menu commands.</summary>
public interface IMenuPluginCapability : IPluginCapability
{
    /// <summary>Gets the main-menu contributions.</summary>
    IReadOnlyCollection<IMenuContribution> MenuContributions { get; }

    /// <summary>
    /// Gets context-menu contributions for the browser list and catalog tree context menus.
    /// <see cref="IMenuItem.Location"/> names the submenu; leave it empty to place the item directly.
    /// </summary>
    IReadOnlyCollection<IMenuContribution> ContextMenuContributions => [];
}
