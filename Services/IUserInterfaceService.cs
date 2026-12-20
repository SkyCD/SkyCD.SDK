using System;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Configuration;

namespace SkyCD.SDK.Services;

/// <summary>Provides access to the host user interface for a plugin.</summary>
public interface IUserInterfaceService
{
    /// <summary>Gets the searchable fields contributed by enabled catalog feature plugins.</summary>
    IReadOnlyList<IDetailsColumn> AvailableDetailsColumns { get; }

    /// <summary>Gets the actions contributed by enabled plugins for reusable catalog searches.</summary>
    IReadOnlyList<SavedSearchAction> AvailableSavedSearchActions => [];

    /// <summary>Shows status text until the returned handle is disposed.</summary>
    IDisposable ShowStatusMessage(string text);

    /// <summary>Shows a progress bar until the returned handle is disposed.</summary>
    /// <param name="maximum">A finite positive total, or null for indeterminate progress.</param>
    /// <param name="text">Optional text shown beside the progress bar.</param>
    IStatusBarProgress ShowStatusProgressBar(double? maximum = null, string? text = null);

    /// <summary>Gets the configuration pages contributed by enabled plugins, keyed by their qualified Options IDs.</summary>
    /// <remarks>Keys use the format <c>plugin:pluginId/pageId</c>, so pages from different plugins cannot collide.</remarks>
    IReadOnlyDictionary<string, IPluginConfigurationPage> AvailableConfigurationPages { get; }
}
