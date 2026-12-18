using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>
/// Capability that runs from host-persisted settings rather than only when its configuration surface is
/// opened. The host applies the saved settings for the plugin before invoking the capability, so an option
/// changed in an Options plugin page affects later work without a restart.
/// </summary>
/// <typeparam name="TSettings">The typed settings model persisted for this plugin.</typeparam>
/// <remarks>
/// The host creates a fresh settings model with defaults when the plugin has no persisted record.
/// Implementations must tolerate repeated calls and must publish nothing when collection is disabled.
/// </remarks>
public interface IPluginSettingsConsumer<TSettings> : IPluginCapability
    where TSettings : class, IModel, new()
{
    /// <summary>Applies the persisted settings of the owning plugin.</summary>
    void ApplySettings(TSettings settings);
}
