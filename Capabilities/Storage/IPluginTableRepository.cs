using System.Collections.Generic;
using System.Linq;
using SkyCD.SDK.Repositories;

namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>A typed table owned by one plugin for lists and advanced data.</summary>
/// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
/// <remarks>
/// Filters, ordering, paging, scalar projections, Count, LongCount and Any run in the plugin store for
/// supported scalar properties and captured values. Unsupported expressions throw
/// <see cref="System.NotSupportedException"/> when executed.
/// </remarks>
public interface IPluginTableRepository<TRecord> : IRepository<TRecord>
    where TRecord : class, IPluginRecord
{
    /// <summary>Gets the table name as seen by the owning plugin, without host namespacing.</summary>
    string Name { get; }

    /// <summary>Creates a query whose filters, ordering and paging run in the plugin store.</summary>
    new IQueryable<TRecord> Query();

    /// <summary>Gets one record by identifier, or null when no record with that identifier exists.</summary>
    TRecord? Get(string id);

    /// <summary>Gets every record in the table.</summary>
    new IReadOnlyList<TRecord> GetAll();

    /// <summary>Creates or replaces the record identified by <see cref="IPluginRecord.Id"/>.</summary>
    void Upsert(TRecord record);

    /// <summary>Deletes the record with the supplied identifier and returns whether one existed.</summary>
    bool Delete(string id);
}
