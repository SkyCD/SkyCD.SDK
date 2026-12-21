using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.Sources.Live;

internal sealed class InternetSourceRefreshTask(IInternetSourceCapability source, CatalogItem folder)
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
