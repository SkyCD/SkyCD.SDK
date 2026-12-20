using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>A configuration page contributed by a plugin and available through the host UI service.</summary>
/// <remarks>The contributed instance creates a fresh draft for every Options session. The host accesses the draft's
/// content on its UI thread and can accept it without requiring a view in headless mode. Creation and acceptance
/// must neither persist settings nor mutate running capabilities. The host owns persistence and disposes each draft.</remarks>
public interface IPluginConfigurationPage : IDisposable
{
    /// <summary>Gets the page title shown in Options.</summary>
    string Title { get; }

    /// <summary>Gets the optional parent group in Options.</summary>
    string? Group => null;

    /// <summary>Gets the relative order among plugin pages.</summary>
    int Order => 0;

    /// <summary>Gets the persisted settings model used by the page.</summary>
    Type SettingsType { get; }

    /// <summary>Creates an isolated draft using the owning plugin's current settings.</summary>
    Task<IPluginConfigurationPage> CreatePageAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the draft's cached, embeddable UI control. In the desktop host this is an Avalonia Control.</summary>
    object Content { get; }

    /// <summary>Validates and snapshots the draft without persisting it. May be called again after a failed Save.</summary>
    Task<PluginConfigurationResult> AcceptAsync(CancellationToken cancellationToken = default);

    /// <summary>Opens the page in Options and completes when the dialog closes. An unavailable page or host UI completes without opening a dialog.</summary>
    Task OpenAsync(CancellationToken cancellationToken = default);
}

/// <summary>A configuration page with a strongly typed settings model.</summary>
/// <typeparam name="TSettings">The persisted settings model of the owning plugin.</typeparam>
public interface IPluginConfigurationPage<TSettings> : IPluginConfigurationPage
    where TSettings : class, IModel, new()
{
    Type IPluginConfigurationPage.SettingsType => typeof(TSettings);

    /// <summary>Creates an isolated draft using the current typed settings.</summary>
    new Task<IPluginConfigurationPage<TSettings>> CreatePageAsync(CancellationToken cancellationToken = default);

    async Task<IPluginConfigurationPage> IPluginConfigurationPage.CreatePageAsync(CancellationToken cancellationToken) =>
        await CreatePageAsync(cancellationToken).ConfigureAwait(false);

    /// <summary>Validates and snapshots the typed draft without persisting it.</summary>
    new Task<PluginConfigurationResult<TSettings>> AcceptAsync(CancellationToken cancellationToken = default);

    async Task<PluginConfigurationResult> IPluginConfigurationPage.AcceptAsync(CancellationToken cancellationToken) =>
        await AcceptAsync(cancellationToken).ConfigureAwait(false);
}
