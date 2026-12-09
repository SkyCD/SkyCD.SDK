using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Configuration;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Runs a live source for catalog folders assigned to one of its supported source types.</summary>
public interface ILiveSource : IPluginCapability
{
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

    /// <summary>Gets whether this source can copy the contents of its cataloged files.</summary>
    bool CanCopyFiles => false;

    /// <summary>Copies a file owned by the source folder into a caller-owned writable stream.</summary>
    /// <param name="folder">The registered source folder and its configuration.</param>
    /// <param name="file">The file with the source-assigned ID and its path relative to the source folder.</param>
    /// <param name="destination">The stream owned by the caller.</param>
    /// <param name="cancellationToken">Cancels the transfer.</param>
    Task CopyFileToAsync(CatalogRecord folder, CatalogRecord file, Stream destination, CancellationToken cancellationToken) =>
        Task.FromException(new NotSupportedException());

    /// <summary>Stops work for a folder whose write token has already been revoked.</summary>
    Task UnregisterAsync(ICatalogMediaToken token, CancellationToken cancellationToken);
}
