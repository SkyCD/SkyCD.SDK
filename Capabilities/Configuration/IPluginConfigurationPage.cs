using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>A configuration page contributed by a plugin and available through the host UI service.</summary>
public interface IPluginConfigurationPage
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
    Task<PluginConfigurationPage> CreatePageAsync(CancellationToken cancellationToken = default);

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
    new Task<PluginConfigurationPage<TSettings>> CreatePageAsync(CancellationToken cancellationToken = default);

    async Task<PluginConfigurationPage> IPluginConfigurationPage.CreatePageAsync(CancellationToken cancellationToken) =>
        await CreatePageAsync(cancellationToken).ConfigureAwait(false);
}
