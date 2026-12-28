using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.PluginData;

/// <summary>A persistent plugin table published as complete, indexed snapshots.</summary>
/// <remarks>
/// Each query or identifier lookup observes one complete snapshot. Queries use the host's supported table
/// expression syntax. Different calls may observe different snapshots if a replacement is published between them.
/// A new table is empty until its first replacement succeeds.
/// </remarks>
public interface IPluginSnapshotCollection<TRecord, TId> : IQueryable<TRecord>
    where TRecord : class, IModel<TId>
    where TId : notnull
{
    /// <summary>Gets the logical table name within the owning plugin.</summary>
    string Name { get; }

    /// <summary>Finds one record by its stable identifier in the current snapshot.</summary>
    TRecord? FindById(TId id);

    /// <summary>Streams a complete replacement and publishes it together with its value indexes.</summary>
    /// <param name="records">The replacement records, with a unique identifier for each record.</param>
    /// <param name="indexes">The value indexes for the replacement snapshot. Names must be unique within the table.</param>
    /// <param name="cancellationToken">Cancels staging before the replacement is published.</param>
    /// <remarks>
    /// The host consumes the record stream incrementally and builds the indexes before publication.
    /// Readers can continue to use the previous complete snapshot while staging runs. A failed or canceled
    /// operation before publication leaves the previous snapshot and its indexes available. A successful
    /// replacement persists across host restarts. An empty stream publishes an empty snapshot.
    /// Concurrent replacements of the same table are serialized by the host.
    /// </remarks>
    Task ReplaceAsync(IAsyncEnumerable<TRecord> records, IReadOnlyList<PluginValueIndex<TRecord>> indexes,
        CancellationToken cancellationToken = default);
}
