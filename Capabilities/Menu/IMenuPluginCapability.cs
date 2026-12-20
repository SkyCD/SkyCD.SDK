using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>Capability contract for plugins that contribute host menu commands.</summary>
public interface IMenuPluginCapability : IPluginCapability
{
    /// <summary>Gets main-menu contributions.</summary>
    /// <remarks>
    /// Items implementing <see cref="IAttachesToExistingMenu"/> are added to their specified existing menu.
    /// Other items are added at the top level, and nested items are supplied through <see cref="IMenuItem.Submenus"/>.
    /// </remarks>
    IReadOnlyCollection<IMenuItem> MenuContributions { get; }

    /// <summary>
    /// Gets context-menu contributions for the browser list and catalog tree context menus.
    /// Use <see cref="IAttachesToExistingMenu"/> to attach to an existing submenu or
    /// <see cref="IMenuItem.Submenus"/> to supply nested menu items.
    /// </summary>
    IReadOnlyCollection<IMenuItem> ContextMenuContributions => [];
}
