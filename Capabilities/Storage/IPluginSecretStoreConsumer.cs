namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>Receives device-local secret storage scoped to the plugin before its services are used.</summary>
public interface IPluginSecretStoreConsumer : IPluginCapability
{
    /// <summary>Receives protected storage isolated to this plugin identity.</summary>
    void InitializeSecretStore(IPluginSecretStore store);
}
