namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>
/// Optional capability hook the host calls, mirroring <see cref="IPluginStorageConsumer"/>, to give a plugin a
/// storage API scoped to the application instead of the open catalog. Unlike <see cref="IPluginStorageConsumer"/>
/// the supplied API stays usable when no catalog is open.
/// </summary>
public interface IPluginAppStorageConsumer : IPluginCapability
{
    /// <summary>
    /// Receives the plugin-scoped, application-lifetime storage API. It remains valid for the whole host process,
    /// across catalog open and close.
    /// </summary>
    void InitializeAppStorage(IPluginAppStorageApi storage);
}
