using SkyCD.SDK.Capabilities.Storage;

namespace SkyCD.SDK.Services;

/// <summary>
/// Application-wide database collections available only through the owning plugin identity. Accept this interface in a capability
/// constructor to access plugin data independently of the open catalog.
/// </summary>
public interface IPluginDatabaseService
{
    /// <summary>Opens a persistent collection in the application database, creating it on first use.</summary>
    /// <param name="name">The collection name as seen by the owning plugin, without host namespacing.</param>
    IPluginCollection OpenCollection(string name);

    /// <summary>Creates an operation-scoped collection that is deleted when disposed.</summary>
    /// <remarks>Each call creates a fresh collection, even when the name is reused.</remarks>
    IPluginTemporaryCollection CreateTemporaryCollection(string name);
}
