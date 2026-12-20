using System;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>An editable, isolated configuration area for one host configuration session.</summary>
/// <remarks>The host accesses the area's content on its UI thread and can validate and commit it without
/// requiring a view in headless mode. The host validates every changed Options area before committing any changed
/// area and disposes each area on close. Disposal aborts any uncommitted changes. Implementations
/// that override disposal must preserve this behavior before releasing their resources.</remarks>
public interface IConfigurationArea : IDisposable
{
    /// <summary>Gets the area's cached, embeddable UI control. In the desktop host this is an Avalonia Control.</summary>
    object Content { get; }

    /// <summary>Gets whether the area contains changes that have not been committed.</summary>
    bool IsChanged { get; }

    /// <summary>Validates the area and updates its own validation errors without persisting settings or mutating running capabilities.</summary>
    /// <returns>True when the area can be committed; otherwise false.</returns>
    Task<bool> ValidateAsync(CancellationToken cancellationToken = default);

    /// <summary>Commits the validated changes to the area's target and clears the changed state after a successful save.</summary>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>Reverts uncommitted changes and releases any resources reserved for them. Isolated areas can use the default implementation.</summary>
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
