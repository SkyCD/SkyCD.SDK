namespace SkyCD.SDK.Capabilities.Provisioning;

/// <summary>
/// Opt-in hook for a capability that consumes a capability published by another plugin, such as one
/// translation plugin serving another feature plugin. The host selects the provider from the enabled
/// plugins and injects it; the plugin never resolves host or plugin services itself.
/// </summary>
/// <remarks>
/// The provider-owned contract stays in the providing plugin's contracts package and appears here only
/// as <typeparamref name="TCapability"/>. Declare the provider with
/// <see cref="SkyCD.SDK.Lifecycle.RequiredPluginAttribute"/> when the consumer cannot run without it;
/// that attribute still gates activation, while this interface supplies the capability object.
/// </remarks>
/// <typeparam name="TCapability">The provider-owned capability contract this plugin requires.</typeparam>
public interface IRequiredPluginCapabilityConsumer<TCapability> : IPluginCapability
    where TCapability : class, IPluginCapability
{
    /// <summary>
    /// Receives the selected provider capability. The value is <see langword="null"/> when no enabled
    /// plugin publishes <typeparamref name="TCapability"/>; implementations must tolerate that state.
    /// </summary>
    void InitializeRequiredCapability(TCapability? capability);
}
