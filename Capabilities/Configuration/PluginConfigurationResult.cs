using SkyCD.SDK.Models;
namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>
/// Result payload for plugin configuration operations.
/// </summary>
/// <typeparam name="TSettings">The typed settings model persisted for this plugin.</typeparam>
public sealed class PluginConfigurationResult<TSettings>
    where TSettings : class, IModel, new()
{
    /// <summary>
    /// Gets whether the configuration flow completed successfully.
    /// </summary>
    public required bool Success { get; init; }

    /// <summary>
    /// Gets whether the configuration surface was dismissed without accepting changes.
    /// </summary>
    public bool Canceled { get; init; }

    /// <summary>
    /// Gets the settings accepted by the user, or null when the flow was canceled or failed.
    /// </summary>
    public TSettings? Settings { get; init; }

    /// <summary>
    /// Gets an optional failure message.
    /// </summary>
    public string? Error { get; init; }
}
