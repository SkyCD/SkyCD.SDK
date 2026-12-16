using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities;

/// <summary>A plugin worker managed by the application's background service host.</summary>
public interface IBackgroundService : IPluginCapability
{
    /// <summary>
    /// Starts the worker after the plugin's host services and settings are available.
    /// Return once startup finishes. The worker can continue running until <see cref="StopAsync"/>.
    /// </summary>
    Task StartAsync(CancellationToken cancellationToken = default);

    /// <summary>Stops the worker and releases its resources on detach or application shutdown.</summary>
    Task StopAsync(CancellationToken cancellationToken = default);
}
