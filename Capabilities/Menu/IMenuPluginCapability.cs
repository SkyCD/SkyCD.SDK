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

    /// <summary>Gets an optional host confirmation to show before starting the command.</summary>
    MenuCommandConfirmation? GetMenuConfirmation(string commandId, MenuCommandContext context) => null;

    /// <summary>
    /// Executes a contributed command.
    /// </summary>
    Task ExecuteMenuCommandAsync(string commandId, MenuCommandContext context,
        CancellationToken cancellationToken = default);
}