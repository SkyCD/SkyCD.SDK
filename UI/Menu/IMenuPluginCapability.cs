using System.Collections.Generic;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.UI.Menu;

/// <summary>Capability contract for plugins that contribute host menu commands.</summary>
public interface IMenuPluginCapability : IPluginCapability
{
    /// <summary>Gets main-menu contributions.</summary>
    /// <remarks>
    /// Each contribution identifies its target menu through <see cref="IPositionedMenuItem.Location"/>.
    /// Nested items are supplied through <see cref="IMenuItem.Submenus"/>.
    /// </remarks>
    IReadOnlyCollection<IPositionedMenuItem> MenuContributions { get; }

    /// <summary>
    /// Gets context-menu contributions for the browser list and catalog tree context menus.
    /// An empty <see cref="IPositionedMenuItem.Location"/> places the item directly in the context menu.
    /// Use <see cref="IMenuItem.Submenus"/> to supply nested menu items.
    /// </summary>
    IReadOnlyCollection<IPositionedMenuItem> ContextMenuContributions => [];
}
