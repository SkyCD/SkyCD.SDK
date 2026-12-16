using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Configuration;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Runs a live source for catalog folders assigned to one of its supported source types.</summary>
public interface ILiveSource : ICatalogFileSource, IBackgroundService
{
    /// <summary>Starts shared source resources before any folder is registered.</summary>
    Task IBackgroundService.StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>Stops shared source resources after the host unregisters its folders.</summary>
    Task IBackgroundService.StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>Gets the Add to List category for the source.</summary>
    LiveSourceType Type { get; }

    /// <summary>Gets the stable source type IDs this plugin handles.</summary>
    IReadOnlyCollection<string> SupportedFolderTypes { get; }

    /// <summary>Creates extra configuration fields for the selected folder type, or returns null.</summary>
    /// <remarks>
    /// SkyCD owns the page lifetime and saves its accepted settings to the source folder.
    /// Creating or accepting the page does not register the source or modify the catalog.
    /// </remarks>
    /// <param name="folderType">The selected folder type ID from <see cref="SupportedFolderTypes"/>.</param>
    /// <param name="catalogPath">The current catalog path, or null if the catalog has no saved path.</param>
    /// <param name="catalogParentId">The target parent ID, or null for the catalog root.</param>
    /// <param name="cancellationToken">Cancels creation of the setup page.</param>
    Task<PluginConfigurationPage?> GetFormFieldsForCreateAsync(string folderType, string? catalogPath,
        string? catalogParentId, CancellationToken cancellationToken = default);

    /// <summary>Starts work for the assigned folder using its host-issued write token.</summary>
    Task RegisterAsync(CatalogRecord folder, ICatalogMediaToken token, CancellationToken cancellationToken);

    /// <summary>Handles explicit Refresh for the current registered folder record and optionally reports progress from 0 to 100.</summary>
    /// <remarks>Sources that update automatically may keep the default implementation.</remarks>
    Task RefreshAsync(CatalogRecord folder, ICatalogMediaToken token, IProgress<int>? progress,
        CancellationToken cancellationToken) => Task.CompletedTask;

    /// <inheritdoc />
    Task<Stream> ICatalogFileSource.OpenCatalogItemAsStreamAsync(CatalogRecord file, CancellationToken cancellationToken) =>
        cancellationToken.IsCancellationRequested
            ? Task.FromCanceled<Stream>(cancellationToken)
            : Task.FromException<Stream>(new CatalogFileSourceNotSupportedException(file.Name));

    /// <summary>Stops work for a folder whose write token has already been revoked.</summary>
    Task UnregisterAsync(ICatalogMediaToken token, CancellationToken cancellationToken);
}
