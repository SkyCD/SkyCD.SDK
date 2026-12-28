using System;
using System.Threading;
using System.Threading.Tasks;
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

    /// <summary>Begins a transaction over the owning plugin's persistent tables.</summary>
    /// <remarks>
    /// Until the transaction commits or rolls back, ordinary commands on tables obtained from this service
    /// instance participate in the transaction, including commands on previously obtained table handles.
    /// Reads on this instance see its uncommitted changes. Other service instances cannot see those changes
    /// until commit. Use one transaction at a time per service instance and issue its commands sequentially.
    /// </remarks>
    /// <exception cref="InvalidOperationException">This service instance already has an active transaction.</exception>
    /// <exception cref="NotSupportedException">The host does not implement plugin table transactions.</exception>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("This host does not support plugin table transactions.");

    /// <summary>Finishes the active transaction and atomically publishes its changes.</summary>
    /// <remarks>
    /// Only a successful commit publishes table change notifications. A failed or canceled commit publishes
    /// no changes and ends the transaction.
    /// </remarks>
    /// <exception cref="InvalidOperationException">There is no active transaction on this service instance.</exception>
    /// <exception cref="NotSupportedException">The host does not implement plugin table transactions.</exception>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("This host does not support plugin table transactions.");

    /// <summary>Finishes the active transaction and discards its uncommitted changes.</summary>
    /// <remarks>Calling this method with no active transaction has no effect on a host that supports transactions.</remarks>
    /// <exception cref="NotSupportedException">The host does not implement plugin table transactions.</exception>
    Task RollbackTransactionAsync() =>
        throw new NotSupportedException("This host does not support plugin table transactions.");

    /// <summary>Creates an operation-scoped typed collection that is deleted when disposed.</summary>
    /// <remarks>Each call creates a fresh collection, even when the name is reused.</remarks>
    /// <param name="name">The collection name as seen by the owning plugin.</param>
    /// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
    /// <typeparam name="TId">The record identifier type.</typeparam>
    ITemporaryCollection<TRecord, TId> CreateTemporaryCollection<TRecord, TId>(string name)
        where TRecord : class, IModel<TId>
        where TId : notnull;
}
