using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Services;

/// <summary>Provides access to the host user interface for a plugin.</summary>
public interface IUserInterfaceService
{
    /// <summary>Gets the searchable fields contributed by enabled catalog feature plugins.</summary>
    IReadOnlyList<IDetailsColumn> SearchFields { get; }

    /// <summary>Shows status text until the returned handle is disposed.</summary>
    IDisposable ShowMessage(string text);

    /// <summary>Shows a progress bar until the returned handle is disposed.</summary>
    /// <param name="maximum">A finite positive total, or null for indeterminate progress.</param>
    /// <param name="text">Optional text shown beside the progress bar.</param>
    IStatusBarProgress ShowProgress(double? maximum = null, string? text = null);

    /// <summary>
    /// Opens Options at the supplied
    /// <see cref="Capabilities.Configuration.PluginConfigurationDescriptor.ConfigurationId"/>
    /// and completes when the dialog closes. An unavailable page or host UI completes without opening a dialog.
    /// </summary>
    /// <param name="pageId">The ID of a page contributed by the calling plugin.</param>
    /// <param name="cancellationToken">Cancels the request before the host starts opening the dialog.</param>
    Task OpenPageAsync(string pageId, CancellationToken cancellationToken = default);
}
