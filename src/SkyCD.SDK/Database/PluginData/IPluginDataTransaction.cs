using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.PluginData;

/// <summary>A transaction over the owning plugin's persistent tables.</summary>
/// <remarks>
/// Use the table handles returned by this transaction for ordinary reads and writes. Those reads see this
/// transaction's own changes. Other handles see the changes only after commit. Table change notifications
/// are published only after a successful commit. Use a transaction sequentially. Disposing an active
/// transaction rolls it back.
/// </remarks>
public interface IPluginDataTransaction : IAsyncDisposable
{
    /// <summary>Gets a typed table through this transaction.</summary>
    /// <param name="name">The collection name as seen by the owning plugin, without host namespacing.</param>
    /// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
    /// <typeparam name="TId">The record identifier type.</typeparam>
    /// <remarks>The returned handle is valid for this transaction's lifetime.</remarks>
    IPluginCollection<TRecord, TId> GetCollection<TRecord, TId>(string name)
        where TRecord : class, IModel<TId>
        where TId : notnull;

    /// <summary>Finishes the transaction by committing all of its changes atomically.</summary>
    /// <remarks>A failed or canceled commit publishes no changes.</remarks>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>Finishes the transaction by discarding its uncommitted changes.</summary>
    Task RollbackAsync();
}
