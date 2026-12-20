using SkyCD.SDK.Capabilities.Storage;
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
    /// Opens the plugin's typed settings record in the shared main plugin table, creating defaults on first read.
    /// </summary>
    /// <remarks>
    /// The main table is shared physically by every plugin, while the host isolates each plugin to its own record.
    /// </remarks>
    /// <typeparam name="TSettings">The plugin-defined settings model.</typeparam>
    IPluginSettingsCollection<TSettings> OpenMainTable<TSettings>() where TSettings : class, IModel, new();

    /// <summary>Opens a typed table owned by this plugin, creating it on first use.</summary>
    /// <param name="name">The table name as seen by the owning plugin, without host namespacing.</param>
    /// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
    IPluginTableCollection<TRecord> OpenTable<TRecord>(string name) where TRecord : class, IPluginRecord;

    /// <summary>Creates an operation-scoped typed table that is deleted when disposed.</summary>
    /// <remarks>Each call creates a fresh table, even when the name is reused.</remarks>
    /// <param name="name">The table name as seen by the owning plugin.</param>
    /// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
    IPluginTemporaryTableCollection<TRecord> CreateTemporaryTable<TRecord>(string name) where TRecord : class, IPluginRecord;
}
