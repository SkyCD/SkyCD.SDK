namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Optional capability hook for reading the host MIME type registry.</summary>
public interface IMimeTypeRegistryConsumer : IPluginCapability
{
    /// <summary>Receives the registry service when the host initializes the capability.</summary>
    void InitializeMimeTypeRegistry(IMimeTypeRegistry registry);
}
