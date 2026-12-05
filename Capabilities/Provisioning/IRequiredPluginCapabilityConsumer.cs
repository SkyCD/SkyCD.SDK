using SkyCD.SDK.Capabilities;

namespace SkyCD.SDK.Capabilities.Provisioning;

/// <summary>
/// Opt-in hook for a capability that consumes a capability published by another plugin, such as one
/// translation plugin serving another feature plugin. The host hands over the provider named by
/// <see cref="ProviderId"/>; the plugin never resolves host or plugin services itself.
/// </summary>
/// <remarks>
/// The provider link is the NuGet dependency: the consuming package references the provider's contracts
/// package, and that contract answers <see cref="ProviderId"/> and picks what it needs from
/// <see cref="IPluginCapabilityProvider"/>. The host does not rank or fall back to another plugin, so the
/// package graph alone decides which provider is used.
/// </remarks>
public interface IRequiredPluginCapabilityConsumer : IPluginCapability
{
    /// <summary>Plugin id of the provider this consuming package depends on.</summary>
    string ProviderId { get; }

    /// <summary>
    /// Receives the provider's capabilities. The value is <see langword="null"/> when the provider is
    /// missing or disabled; implementations must tolerate that state.
    /// </summary>
    void InitializeRequiredProvider(IPluginCapabilityProvider? provider);
}
