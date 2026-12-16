using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.Services;

/// <summary>Attaches background tasks created for runtime resources such as registered catalog folders.</summary>
public interface IBackgroundTaskService
{
    /// <summary>
    /// Schedules a standalone task. Dispose the returned registration to cancel the task and wait for it to stop.
    /// The cancellation token cancels attachment.
    /// </summary>
    Task<IAsyncDisposable> AttachAsync(IBackgroundTask task, CancellationToken cancellationToken = default);
}
