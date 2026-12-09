using SkyCD.SDK.Capabilities.Storage;

namespace SkyCD.SDK.Services;

/// <summary>
/// Host-provided document storage isolated by plugin identity. Accept this interface in a capability
/// constructor for application-wide data. Mark the parameter with <see cref="CatalogStorageAttribute"/>
/// for records that belong to the currently open catalog.
/// </summary>
public interface IPluginDocumentService
{
    /// <summary>Opens a persistent collection in the assigned storage scope, creating it on first use.</summary>
    /// <param name="name">The collection name as seen by the owning plugin, without host namespacing.</param>
    IPluginCollection OpenCollection(string name);

    /// <summary>Creates an operation-scoped collection that is deleted when disposed.</summary>
    /// <remarks>Each call creates a fresh collection, even when the name is reused.</remarks>
    IPluginTemporaryCollection CreateTemporaryCollection(string name);
}
