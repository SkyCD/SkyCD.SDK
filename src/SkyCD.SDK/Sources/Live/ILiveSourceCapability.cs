using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Catalog.Items;
using SkyCD.SDK.Plugins;
using SkyCD.SDK.Properties;
using SkyCD.SDK.Sources;
using SkyCD.SDK.Sources.Exceptions;
using SkyCD.SDK.Sources.Live.Configuration;

namespace SkyCD.SDK.Sources.Live;

/// <summary>Runs a live source for catalog folders assigned to one of its supported source types.</summary>
public interface ILiveSourceCapability : ICatalogFileSourceCapability
{
    /// <summary>Gets the Add to List category for the source.</summary>
    LiveSourceType Type { get; }

    /// <summary>The concrete configuration model that describes this source's persisted settings.</summary>
    Type ConfigurationModelType { get; }

    /// <summary>Gets the stable source type IDs this plugin handles.</summary>
    IReadOnlyCollection<string> SupportedFolderTypes { get; }

    /// <summary>Creates an isolated configuration area for the selected live source.</summary>
    /// <remarks>
    /// On source creation, the host validates the area even if it has no edits and obtains its validated model using
    /// <see cref="ILiveSourceConfigurationArea.Configuration"/>. The host persists the configuration on the new
    /// folder before registration. A source without editable fields still returns an area with its default configuration.
    /// Creating, validating, reading or disposing the area must not modify the catalog.
    /// </remarks>
    /// <param name="folderType">The selected folder type ID from <see cref="SupportedFolderTypes"/>.</param>
    /// <param name="catalogPath">The current catalog path, or null if the catalog has no saved path.</param>
    /// <param name="catalogParentId">The target parent ID, or null for the catalog root.</param>
    /// <param name="initialConfiguration">The initial model, or null for a new folder. The area must leave this instance unmodified.</param>
    /// <param name="cancellationToken">Cancels creation of the configuration area.</param>
    Task<ILiveSourceConfigurationArea> CreateConfigurationAreaAsync(string folderType, string? catalogPath,
        string? catalogParentId, ILiveSourceConfigurationModel? initialConfiguration,
        CancellationToken cancellationToken = default);

    /// <summary>Starts work for the assigned folder.</summary>
    /// <remarks>The folder's live-source configuration property contains an instance of <see cref="ConfigurationModelType"/>.</remarks>
    Task RegisterAsync(CatalogItem folder, CancellationToken cancellationToken);

    /// <summary>Creates standalone tasks for a registered folder.</summary>
    /// <remarks>
    /// The host calls this after <see cref="RegisterAsync"/> and stops the tasks before
    /// <see cref="UnregisterAsync"/>. By default Internet folders with automatic refresh enabled
    /// receive an hourly refresh task. Sources can return their own tasks or an empty list.
    /// </remarks>
    IReadOnlyList<IBackgroundTask> CreateBackgroundTasks(CatalogItem folder) =>
        Type == LiveSourceType.InternetSource &&
        folder.Properties.GetValue<ILiveSourceConfigurationModel>(KnownPropertyKeys.LiveSourceConfiguration)?.IsEnabled == true
            ? [new LiveSourceRefreshTask(this, folder)]
            : [];

    /// <summary>Handles explicit Refresh for the current registered folder record and optionally reports progress from 0 to 100.</summary>
    /// <remarks>
    /// The default refresh reloads an opted-in Internet folder.
    /// Sources can override this to perform a different refresh operation or to report progress.
    /// </remarks>
    Task RefreshAsync(CatalogItem folder, IProgress<int>? progress,
        CancellationToken cancellationToken) =>
        Type == LiveSourceType.InternetSource &&
        folder.Properties.GetValue<ILiveSourceConfigurationModel>(KnownPropertyKeys.LiveSourceConfiguration)?.IsEnabled == true
            ? RegisterAsync(folder, cancellationToken)
            : Task.CompletedTask;

    /// <inheritdoc />
    Task<Stream> ICatalogFileSourceCapability.OpenCatalogItemAsStreamAsync(CatalogItem file, CancellationToken cancellationToken) =>
        cancellationToken.IsCancellationRequested
            ? Task.FromCanceled<Stream>(cancellationToken)
            : Task.FromException<Stream>(new CatalogFileSourceNotSupportedException(file.Name));

    /// <summary>Stops work for a folder.</summary>
    Task UnregisterAsync(string folderId, CancellationToken cancellationToken);
}
