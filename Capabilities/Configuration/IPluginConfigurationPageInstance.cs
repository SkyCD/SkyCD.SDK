using System;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>An editable instance of a plugin Options page that owns its persistence lifecycle.</summary>
/// <remarks>The host validates all changed page instances before committing any of them. Disposal aborts any
/// uncommitted changes. Implementations that override disposal must preserve this behavior before releasing resources.</remarks>
public interface IPluginConfigurationPageInstance : IConfigurationArea
{
    /// <summary>Commits the validated changes to the instance's target and clears the changed state after a successful save.</summary>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>Reverts uncommitted changes and releases any resources reserved for them. Isolated instances can use the default implementation.</summary>
    /// <remarks>Disposal waits for this operation to complete. Implementations must support synchronous disposal
    /// without depending on the caller's synchronization context. An asynchronous caller can await this method before disposal.</remarks>
    Task AbortAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    void IDisposable.Dispose()
    {
        if (IsChanged)
        {
            AbortAsync().GetAwaiter().GetResult();
        }
    }
}
