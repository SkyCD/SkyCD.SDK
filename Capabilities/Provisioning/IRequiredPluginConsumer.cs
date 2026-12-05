using SkyCD.SDK.Capabilities;

namespace SkyCD.SDK.Capabilities.Provisioning;

/// <summary>
/// Opt-in hook for a capability that consumes another plugin, such as one translation plugin serving
/// another feature plugin. The host hands over the service container of the plugin named by
/// <see cref="ProviderId"/>; the plugin never resolves host or plugin services itself.
/// </summary>
/// <remarks>
/// The provider link is the NuGet dependency: the consuming package references the provider's contracts
/// package, and that package names its own plugin id. The host does not rank or fall back to another
/// plugin, so the package graph alone decides the provider.
/// </remarks>
public interface IRequiredPluginConsumer : IPluginCapability
{
    /// <summary>Plugin id of the provider this consuming package depends on.</summary>
    string ProviderId { get; }

    /// <summary>
    /// Receives the service container of the provider plugin. The value is <see langword="null"/> when the
    /// provider is missing or disabled; implementations must tolerate that state.
    /// </summary>
    void InitializeRequiredPlugin(IPluginServiceContainer? provider);
}
