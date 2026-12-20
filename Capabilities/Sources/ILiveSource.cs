using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Plugins;
using SkyCD.SDK.Capabilities.Sources.Exceptions;
using SkyCD.SDK.Properties;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Runs a live source for catalog folders assigned to one of its supported source types.</summary>
public interface ILiveSource : ICatalogFileSource
{
    /// <summary>Gets the Add to List category for the source.</summary>
    LiveSourceType Type { get; }

    /// <summary>The concrete configuration model that describes this source's persisted settings.</summary>
    Type ConfigurationModelType { get; }

    /// <summary>Gets the stable source type IDs this plugin handles.</summary>
    IReadOnlyCollection<string> SupportedFolderTypes { get; }

    /// <summary>Creates an isolated configuration area for the selected live source, or returns null when no extra fields are needed.</summary>
    /// <remarks>
    /// On source creation, the host validates and commits the area even if the area has no edits. Commit submits the
    /// validated model through <paramref name="setConfiguration"/>. The host persists the submitted configuration on
    /// the new folder before registration. Creating, validating or aborting the area must not modify the catalog.
    /// </remarks>
    /// <param name="folderType">The selected folder type ID from <see cref="SupportedFolderTypes"/>.</param>
    /// <param name="catalogPath">The current catalog path, or null if the catalog has no saved path.</param>
    /// <param name="catalogParentId">The target parent ID, or null for the catalog root.</param>
    /// <param name="initialConfiguration">The initial model, or null for a new folder. The area must leave this instance unmodified until commit.</param>
    /// <param name="setConfiguration">Submits a validated model matching <see cref="ConfigurationModelType"/> during commit.</param>
    /// <param name="cancellationToken">Cancels creation of the configuration area.</param>
    Task<IConfigurationArea?> CreateConfigurationAreaAsync(string folderType, string? catalogPath,
        string? catalogParentId, ILiveSourceConfigurationModel? initialConfiguration,
        Action<ILiveSourceConfigurationModel> setConfiguration, CancellationToken cancellationToken = default);

    /// <summary>Starts work for the assigned folder using its host-issued write token.</summary>
    /// <remarks>The folder's live-source configuration property contains an instance of <see cref="ConfigurationModelType"/>.</remarks>
    Task RegisterAsync(CatalogItem folder, ICatalogMediaToken token, CancellationToken cancellationToken);

    /// <summary>Creates standalone tasks for a registered folder.</summary>
    /// <remarks>
    /// The host calls this after <see cref="RegisterAsync"/> and stops the tasks before
    /// <see cref="UnregisterAsync"/>. By default Internet folders with automatic refresh enabled
    /// receive an hourly refresh task. Sources can return their own tasks or an empty list.
    /// </remarks>
    IReadOnlyList<IBackgroundTask> CreateBackgroundTasks(CatalogItem folder, ICatalogMediaToken token) =>
        Type == LiveSourceType.InternetSource &&
        folder.Properties.GetValue<ILiveSourceConfigurationModel>(KnownPropertyKeys.LiveSourceConfiguration)?.IsEnabled == true
            ? [new LiveSourceRefreshTask(this, folder, token)]
            : [];

    /// <summary>Handles explicit Refresh for the current registered folder record and optionally reports progress from 0 to 100.</summary>
    /// <remarks>
    /// The default refresh reloads an opted-in Internet folder using its existing registration token.
    /// Sources can override this to perform a different refresh operation or to report progress.
    /// </remarks>
    Task RefreshAsync(CatalogItem folder, ICatalogMediaToken token, IProgress<int>? progress,
        CancellationToken cancellationToken) =>
        Type == LiveSourceType.InternetSource &&
        folder.Properties.GetValue<ILiveSourceConfigurationModel>(KnownPropertyKeys.LiveSourceConfiguration)?.IsEnabled == true
            ? RegisterAsync(folder, token, cancellationToken)
            : Task.CompletedTask;

    /// <inheritdoc />
    Task<Stream> ICatalogFileSource.OpenCatalogItemAsStreamAsync(CatalogItem file, CancellationToken cancellationToken) =>
        cancellationToken.IsCancellationRequested
            ? Task.FromCanceled<Stream>(cancellationToken)
            : Task.FromException<Stream>(new CatalogFileSourceNotSupportedException(file.Name));

    /// <summary>Stops work for a folder whose write token has already been revoked.</summary>
    Task UnregisterAsync(ICatalogMediaToken token, CancellationToken cancellationToken);
}
