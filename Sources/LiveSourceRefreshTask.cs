using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Catalog;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.Sources;

internal sealed class LiveSourceRefreshTask(ILiveSourceCapability source, CatalogItem folder)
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

        return source.RefreshAsync(folder, progress: null, cancellationToken);
    }
}
