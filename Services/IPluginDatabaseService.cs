using SkyCD.SDK.Capabilities.Storage;

namespace SkyCD.SDK.Services;

/// <summary>
/// Database collections available only through the owning plugin identity. Collections may belong to the
/// SkyCD installation or to an individual catalog.
/// </summary>
public interface IPluginDatabaseService
{
    /// <summary>Opens a persistent collection in the application database, creating it on first use.</summary>
    /// <param name="name">The collection name as seen by the owning plugin, without host namespacing.</param>
    IPluginCollection OpenCollection(string name);

    /// <summary>Opens a persistent collection belonging to the active catalog, or returns null when none is open.</summary>
    /// <remarks>Each collection is bound to the catalog active when it was opened. Supported catalog formats persist its records.</remarks>
    /// <param name="name">The collection name as seen by the owning plugin, without host namespacing.</param>
    IPluginCollection? OpenCatalogCollection(string name);

    /// <summary>Creates an operation-scoped collection that is deleted when disposed.</summary>
    /// <remarks>Each call creates a fresh collection, even when the name is reused.</remarks>
    IPluginTemporaryCollection CreateTemporaryCollection(string name);
}
