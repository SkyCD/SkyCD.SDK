using System;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.PluginData;

/// <summary>A queryable collection of typed records owned by one plugin.</summary>
/// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
/// <typeparam name="TId">The record identifier type.</typeparam>
/// <remarks>Supported filters, ordering, paging, scalar projections and aggregate operations run in the store.
/// Unsupported query expressions throw <see cref="NotSupportedException"/> when executed.
/// A transaction started through this collection uses the owning plugin database service's scope.</remarks>
public interface IPluginCollection<TRecord, TId> : IQueryableCollection<TRecord, TId>, ITransactionalDatabase
    where TRecord : class, IModel<TId>
    where TId : notnull
{
    /// <summary>Gets the collection name as seen by the owning plugin, without host namespacing.</summary>
    string Name { get; }

    /// <summary>Gets or replaces the record with the supplied identifier.</summary>
    /// <remarks>Assigning inserts a new record or replaces the existing record. The identifier must match the record ID.</remarks>
    new TRecord? this[TId id] { get; set; }
}
