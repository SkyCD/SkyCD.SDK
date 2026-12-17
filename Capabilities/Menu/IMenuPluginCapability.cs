using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>
/// Capability contract for plugins that contribute host menu commands.
/// </summary>
public interface IMenuPluginCapability : IPluginCapability
{
    /// <summary>
    /// Gets declarative menu contributions.
    /// </summary>
    IReadOnlyCollection<MenuContribution> GetMenuContributions();

    /// <summary>
    /// Gets declarative context-menu contributions for the browser list and catalog tree context menus.
    /// <see cref="MenuContribution.Location"/> names the submenu; leave it empty to place the item directly.
    /// </summary>
    IReadOnlyCollection<MenuContribution> GetContextMenuContributions() => [];

    /// <summary>
    /// Executes a contributed command.
    /// </summary>
    Task ExecuteMenuCommandAsync(string commandId, MenuCommandContext context,
        CancellationToken cancellationToken = default);
}