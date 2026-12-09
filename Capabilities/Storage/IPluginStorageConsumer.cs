namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>
/// Optional capability hook the host calls, mirroring <c>IOAuthClient.InitializeOAuth</c>, to give a plugin a
/// catalog storage scoped to its own identity before its services are published.
/// </summary>
public interface IPluginStorageConsumer : IPluginCapability
{
    /// <summary>Receives plugin storage that follows the open catalog. Collection operations require an open catalog.</summary>
    void InitializeStorage(IPluginDataStorage storage);
}
