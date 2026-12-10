using System;

namespace SkyCD.SDK.Capabilities.LicenseInventory;

/// <summary>Lets a provider plugin offer a normalizer to the License Inventory plugin.</summary>
public interface ILicenseInventoryProviderRegistry : IPluginCapability
{
    /// <summary>
    /// Registers the provider. Dispose the returned registration when the provider is disabled
    /// or when its required-plugin container changes.
    /// </summary>
    IDisposable Register(ILicenseInventoryProvider provider);
}
