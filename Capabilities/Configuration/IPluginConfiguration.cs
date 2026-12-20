using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>One configuration page contributed by a plugin.</summary>
public interface IPluginConfiguration
{
    /// <summary>Gets the page title shown in Options.</summary>
    string Title { get; }

    /// <summary>Gets the optional parent group in Options.</summary>
    string? Group => null;

    /// <summary>Gets the relative order among plugin pages.</summary>
    int Order => 0;

    /// <summary>Gets the typed settings model used by this page.</summary>
    Type SettingsType { get; }

    /// <summary>Creates an isolated draft from the host's current settings snapshot.</summary>
    Task<PluginConfigurationPage> CreatePageAsync(IModel currentSettings, CancellationToken cancellationToken = default);
}

/// <summary>A configuration page with a strongly typed settings model.</summary>
/// <typeparam name="TSettings">The persisted settings model of the owning plugin.</typeparam>
public interface IPluginConfiguration<TSettings> : IPluginConfiguration
    where TSettings : class, IModel, new()
{
    Type IPluginConfiguration.SettingsType => typeof(TSettings);

    /// <summary>Creates an isolated draft from the current typed settings.</summary>
    Task<PluginConfigurationPage<TSettings>> CreatePageAsync(TSettings currentSettings,
        CancellationToken cancellationToken = default);

    async Task<PluginConfigurationPage> IPluginConfiguration.CreatePageAsync(IModel currentSettings,
        CancellationToken cancellationToken)
    {
        if (currentSettings is not TSettings settings)
        {
            throw new ArgumentException("The settings model does not match the configuration page.", nameof(currentSettings));
        }

        return await CreatePageAsync(settings, cancellationToken).ConfigureAwait(false);
    }
}
