using System;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.PluginData;

/// <summary>
/// Application-scoped plugin data collections available only through the owning plugin identity. Accept this interface
/// in a capability constructor to access plugin data independently of the open catalog.
/// </summary>
public interface IPluginDatabaseService
{
    /// <summary>
    /// Gets the owning plugin's typed settings collection, creating defaults on first read.
    /// </summary>
    /// <remarks>
    /// The settings table is shared physically by every plugin, while the host isolates each plugin to its own record.
    /// The model provides its stable logical ID independently of the plugin identity used by the host.
    /// </remarks>
    /// <typeparam name="TSettings">The plugin-defined settings model.</typeparam>
    /// <typeparam name="TId">The settings model identifier type.</typeparam>
    IPluginSettingsCollection<TSettings, TId> GetSettingsCollection<TSettings, TId>()
        where TSettings : class, IModel<TId>, new()
        where TId : notnull;

    /// <summary>Gets a typed collection owned by this plugin, creating it on first use.</summary>
    /// <param name="name">The collection name as seen by the owning plugin, without host namespacing.</param>
    /// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
    /// <typeparam name="TId">The record identifier type.</typeparam>
    IPluginCollection<TRecord, TId> GetCollection<TRecord, TId>(string name)
        where TRecord : class, IModel<TId>
        where TId : notnull;

    /// <summary>Gets a persistent indexed snapshot table owned by this plugin.</summary>
    /// <param name="name">The logical snapshot table name, scoped to the owning plugin.</param>
    /// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
    /// <typeparam name="TId">The record identifier type.</typeparam>
    /// <remarks>Repeated calls for the same name and model address the same snapshot table.</remarks>
    /// <exception cref="NotSupportedException">The host does not implement snapshot tables.</exception>
    IPluginSnapshotCollection<TRecord, TId> GetSnapshotCollection<TRecord, TId>(string name)
        where TRecord : class, IModel<TId>
        where TId : notnull =>
        throw new NotSupportedException("This host does not support plugin snapshot tables.");

    /// <summary>Creates an operation-scoped typed collection that is deleted when disposed.</summary>
    /// <remarks>Each call creates a fresh collection, even when the name is reused.</remarks>
    /// <param name="name">The collection name as seen by the owning plugin.</param>
    /// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
    /// <typeparam name="TId">The record identifier type.</typeparam>
    ITemporaryCollection<TRecord, TId> CreateTemporaryCollection<TRecord, TId>(string name)
        where TRecord : class, IModel<TId>
        where TId : notnull;
}
