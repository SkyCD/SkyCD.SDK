using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>Capability contract for plugins that contribute host menu commands.</summary>
public interface IMenuPluginCapability : IPluginCapability
{
    /// <summary>Gets main-menu contributions.</summary>
    /// <remarks>
    /// Each contribution identifies its target menu through <see cref="IAttachesToExistingMenu.Location"/>.
    /// Nested items are supplied through <see cref="IMenuItem.Submenus"/>.
    /// </remarks>
    IReadOnlyCollection<IAttachesToExistingMenu> MenuContributions { get; }

    /// <summary>
    /// Gets context-menu contributions for the browser list and catalog tree context menus.
    /// An empty <see cref="IAttachesToExistingMenu.Location"/> places the item directly in the context menu.
    /// Use <see cref="IMenuItem.Submenus"/> to supply nested menu items.
    /// </summary>
    IReadOnlyCollection<IAttachesToExistingMenu> ContextMenuContributions => [];
}
