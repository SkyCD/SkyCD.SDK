using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>A menu item that executes a plugin command.</summary>
public interface IMenuContribution : IMenuItem
{
    /// <summary>Executes this menu item with the current catalog and selection.</summary>
    Task Execute(MenuCommandContext context, CancellationToken cancellationToken = default);
}
