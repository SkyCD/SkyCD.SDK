using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Plugins;
using SkyCD.SDK.Database.Catalog.Properties;
using SkyCD.SDK.Sources.Live.Configuration;

namespace SkyCD.SDK.Sources.Live;

/// <summary>A live source that collects entries and downloads files from a remote service or connection.</summary>
public interface IInternetSourceCapability : ILiveSourceCapability
{
    /// <summary>Checks whether the remote file identified by a registered catalog item still exists.</summary>
    /// <param name="item">The current catalog item identifying the file.</param>
    /// <param name="cancellationToken">Cancels the existence check.</param>
    /// <returns>True when the file exists, or false when the source confirms that the file is absent.</returns>
    /// <remarks>Resolve the item within its source registration. Connection and authentication failures
    /// should be reported as exceptions so the host can distinguish them from a missing file.</remarks>
    Task<bool> ExistsAsync(CatalogItem item, CancellationToken cancellationToken = default);

    /// <summary>Downloads the contents of a cataloged file belonging to a registered source.</summary>
    /// <remarks>The host supplies the current catalog item from the registered folder. Use its
    /// <see cref="CatalogItem.Path"/>, item identity and <see cref="KnownPropertyKeys.LiveSourceRecordId"/>
    /// to resolve the source file within that registration.
    /// The caller retains ownership of the destination stream.</remarks>
    /// <param name="item">The catalog item identifying the file to download.</param>
    /// <param name="destination">The caller-owned writable stream that receives the downloaded data.</param>
    /// <param name="cancellationToken">Cancels the download.</param>
    Task DownloadAsync(CatalogItem item, Stream destination, CancellationToken cancellationToken = default);

    /// <summary>Schedules an hourly refresh when the folder has automatic refresh enabled.</summary>
    IReadOnlyList<IBackgroundTask> ILiveSourceCapability.CreateBackgroundTasks(CatalogItem folder) =>
        folder.Properties.GetValue<ILiveSourceConfigurationModel>(KnownPropertyKeys.LiveSourceConfiguration)?.IsEnabled == true
            ? [new InternetSourceRefreshTask(this, folder)]
            : [];

    /// <summary>Reloads the registered folder when automatic refresh is enabled.</summary>
    Task ILiveSourceCapability.RefreshAsync(CatalogItem folder, IProgress<int>? progress,
        CancellationToken cancellationToken) =>
        folder.Properties.GetValue<ILiveSourceConfigurationModel>(KnownPropertyKeys.LiveSourceConfiguration)?.IsEnabled == true
            ? RegisterAsync(folder, cancellationToken)
            : Task.CompletedTask;
}
