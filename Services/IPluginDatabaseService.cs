using SkyCD.SDK.Models;
using SkyCD.SDK.Collections;

namespace SkyCD.SDK.Services;

/// <summary>
/// Application-scoped plugin data collections available only through the owning plugin identity. Accept this interface
/// in a capability constructor to access plugin data independently of the open catalog.
/// </summary>
public interface IPluginDatabaseService
{
    /// <summary>
    /// Opens the plugin's typed settings record in the shared plugin settings table, creating defaults on first read.
    /// </summary>
    /// <remarks>
    /// The settings table is shared physically by every plugin, while the host isolates each plugin to its own record.
    /// The model provides its stable logical ID independently of the plugin identity used by the host.
    /// </remarks>
    /// <typeparam name="TSettings">The plugin-defined settings model.</typeparam>
    /// <typeparam name="TId">The settings model identifier type.</typeparam>
    IPluginSettingsCollection<TSettings, TId> OpenSettingsTable<TSettings, TId>()
        where TSettings : class, IModel<TId>, new()
        where TId : notnull;

    /// <summary>Opens a typed table owned by this plugin, creating it on first use.</summary>
    /// <param name="name">The table name as seen by the owning plugin, without host namespacing.</param>
    /// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
    /// <typeparam name="TId">The record identifier type.</typeparam>
    IPluginTableCollection<TRecord, TId> OpenTable<TRecord, TId>(string name)
        where TRecord : class, IModel<TId>
        where TId : notnull;

    /// <summary>Creates an operation-scoped typed table that is deleted when disposed.</summary>
    /// <remarks>Each call creates a fresh table, even when the name is reused.</remarks>
    /// <param name="name">The table name as seen by the owning plugin.</param>
    /// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
    /// <typeparam name="TId">The record identifier type.</typeparam>
    IPluginTemporaryTableCollection<TRecord, TId> CreateTemporaryTable<TRecord, TId>(string name)
        where TRecord : class, IModel<TId>
        where TId : notnull;
}
