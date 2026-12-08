namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>
/// Host-provided plugin data storage scoped to the application rather than the currently open catalog. Persistent collections
/// live in the host's working database, survive SkyCD restarts, and stay available when no catalog is open,
/// so a plugin can keep application-wide data (for example trusted remote host keys) independent of any
/// catalog. The host namespaces collection names by the plugin id exactly like <see cref="IPluginStorageApi"/>,
/// so distinct plugins never collide and a plugin reuses data it already wrote under the same name.
/// </summary>
/// <remarks>
/// Use this API for data that belongs to the plugin across the whole installation. Use
/// <see cref="IPluginStorageApi"/> instead when records must travel with, and be removed alongside, a single
/// catalog file.
/// </remarks>
public interface IPluginDataStorage
{
    /// <summary>Opens an application-scoped collection owned by this plugin, creating it on first use.</summary>
    /// <param name="name">The collection name as seen by the owning plugin, without host namespacing.</param>
    IPluginCollection OpenCollection(string name);

    /// <summary>Creates an operation-scoped collection that is deleted when disposed.</summary>
    /// <remarks>Each call creates a fresh collection, even when the name is reused.</remarks>
    IPluginTemporaryCollection CreateTemporaryCollection(string name);
}
