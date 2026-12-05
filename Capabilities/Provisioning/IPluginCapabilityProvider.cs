namespace SkyCD.SDK.Capabilities.Provisioning;

/// <summary>
/// Read-only view of the capabilities one plugin publishes, handed to a capability that depends on
/// another plugin. Consumers ask for the contract they need and never see the provider assembly.
/// </summary>
public interface IPluginCapabilityProvider
{
    /// <summary>
    /// Returns the provider capability implementing <typeparamref name="TCapability"/>, or
    /// <see langword="null"/> when the provider does not publish that contract.
    /// </summary>
    TCapability? GetCapability<TCapability>()
        where TCapability : class, IPluginCapability;
}
