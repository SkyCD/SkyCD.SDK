using SkyCD.SDK.Models;
namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>
/// Request payload for opening a plugin configuration surface.
/// </summary>
/// <typeparam name="TSettings">The typed settings model persisted for this plugin.</typeparam>
public sealed class PluginConfigurationRequest<TSettings>
    where TSettings : class, IModel, new()
{
    /// <summary>
    /// Gets the configuration identifier the plugin is expected to handle.
    /// </summary>
    public required string ConfigurationId { get; init; }

    /// <summary>
    /// Gets the settings currently persisted for the plugin, or defaults when none exist.
    /// </summary>
    public TSettings CurrentSettings { get; init; } = new();
}
