using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.PluginData;

/// <summary>A queryable collection of typed records owned by one plugin.</summary>
/// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
/// <typeparam name="TId">The record identifier type.</typeparam>
/// <remarks>Supported filters, ordering, paging, scalar projections and aggregate operations run in the store.
/// Unsupported query expressions throw <see cref="NotSupportedException"/> when executed.</remarks>
public interface IPluginCollection<TRecord, TId> : IQueryableCollection<TRecord, TId>
    where TRecord : class, IModel<TId>
    where TId : notnull
{
    /// <summary>Gets the collection name as seen by the owning plugin, without host namespacing.</summary>
    string Name { get; }

    /// <summary>Gets or replaces the record with the supplied identifier.</summary>
    /// <remarks>Assigning inserts a new record or replaces the existing record. The identifier must match the record ID.</remarks>
    new TRecord? this[TId id] { get; set; }

    /// <summary>Inserts or replaces records by identifier as one atomic batch.</summary>
    /// <param name="records">A batch containing at most one record for each identifier.</param>
    /// <param name="cancellationToken">Cancels the batch before it commits.</param>
    /// <remarks>An empty batch has no effect. If a batch fails or is canceled before commit, it publishes no changes.</remarks>
    /// <exception cref="NotSupportedException">The host does not implement bulk writes.</exception>
    Task UpsertRangeAsync(IReadOnlyList<TRecord> records, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("This host does not support bulk plugin table writes.");

    /// <summary>Removes records by identifier as one atomic batch.</summary>
    /// <param name="ids">The identifiers to remove. Missing or repeated identifiers have no effect.</param>
    /// <param name="cancellationToken">Cancels the batch before it commits.</param>
    /// <remarks>An empty batch has no effect. If a batch fails or is canceled before commit, it publishes no changes.</remarks>
    /// <exception cref="NotSupportedException">The host does not implement bulk writes.</exception>
    Task RemoveRangeAsync(IReadOnlyList<TId> ids, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("This host does not support bulk plugin table writes.");
}
