using System;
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

    /// <summary>Executes a synchronous operation atomically across the owning plugin's persistent collections.</summary>
    /// <remarks>The host rolls back writes if the callback throws. The callback must not perform asynchronous work.</remarks>
    /// <exception cref="NotSupportedException">This host does not support plugin database transactions.</exception>
    void RunInBatch(Action operation) => throw new NotSupportedException();

    /// <summary>Creates an operation-scoped collection that is deleted when disposed.</summary>
    /// <remarks>Each call creates a fresh collection, even when the name is reused.</remarks>
    IPluginTemporaryCollection CreateTemporaryCollection(string name);
}
