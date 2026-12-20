using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Plugins;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Sources;

internal sealed class LiveSourceRefreshTask(ILiveSource source, CatalogItem folder, ILiveSourceWriter writer)
    : IBackgroundTask
{
    private bool initialRun = true;

    public int RescheduleInterval => 60 * 60;

    public Task RunAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (initialRun)
        {
            // Registration performs the initial load.
            initialRun = false;
            return Task.CompletedTask;
        }

        return source.RefreshAsync(folder, writer, progress: null, cancellationToken);
    }
}
