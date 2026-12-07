namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Allows a plugin capability to receive the host's online metadata HTTP fetcher factory.</summary>
public interface IOnlineMetadataHttpFetcherConsumer : IPluginCapability
{
    /// <summary>Receives the factory before the host makes the capability available for lookup.</summary>
    void InitializeOnlineMetadataHttpFetcherFactory(IOnlineMetadataHttpFetcherFactory factory);
}
