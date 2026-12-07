namespace SkyCD.SDK.Capabilities.Networking;

/// <summary>Allows a plugin capability to receive the host's web fetcher factory.</summary>
public interface IPluginWebFetcherConsumer : IPluginCapability
{
    /// <summary>Receives the factory before the host makes the capability available for use.</summary>
    void InitializeWebFetcherFactory(IPluginWebFetcherFactory factory);
}
