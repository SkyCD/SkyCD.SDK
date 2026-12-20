using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>Capability contract for plugins that contribute host menu commands.</summary>
public interface IMenuPluginCapability : IPluginCapability
{
    /// <summary>Gets top-level menu contributions grouped by stable host menu identifier.</summary>
    /// <remarks>Each key identifies a host menu such as File or Tools. Nested items are supplied through <see cref="IMenuItem.Submenus"/>.</remarks>
    IReadOnlyDictionary<string, IReadOnlyCollection<IMenuItem>> MenuContributions { get; }

    /// <summary>
    /// Gets context-menu contributions for the browser list and catalog tree context menus.
    /// Use <see cref="IMenuItem.Submenus"/> to supply nested menu items.
    /// </summary>
    IReadOnlyCollection<IMenuItem> ContextMenuContributions => [];
}
