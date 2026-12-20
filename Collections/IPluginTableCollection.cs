using System;
using SkyCD.SDK.Capabilities.Storage;

namespace SkyCD.SDK.Collections;

/// <summary>A queryable collection of typed records in a table owned by one plugin.</summary>
/// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
/// <remarks>Supported filters, ordering, paging, scalar projections and aggregate operations run in the store.
/// Unsupported query expressions throw <see cref="NotSupportedException"/> when executed.</remarks>
public interface IPluginTableCollection<TRecord> : ICatalogQueryableCollection<TRecord>
    where TRecord : class, IPluginRecord
{
    /// <summary>Gets the table name as seen by the owning plugin, without host namespacing.</summary>
    string Name { get; }

    /// <summary>Gets or replaces the record with the supplied identifier.</summary>
    /// <remarks>Assigning inserts a new record or replaces the existing record. The identifier must match the record ID.</remarks>
    new TRecord? this[string id] { get; set; }
}
