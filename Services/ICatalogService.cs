using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Extensions;

namespace SkyCD.SDK.Services;

/// <summary>Provides document access to a SkyCD catalog.</summary>
public interface ICatalogService
{
    /// <summary>Gets the path of the active saved catalog, or null if none is available.</summary>
    string? OpenedCatalogPath { get; }

    /// <summary>Captures the current catalog records when called and returns their forward-only stream.</summary>
    /// <remarks>Changes to the active catalog after this call do not affect the returned records.</remarks>
    IAsyncEnumerable<CatalogRecord> ReadDocumentsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var query = QueryDocuments();
        var snapshot = query.Provider is ICatalogQueryProvider provider
            ? provider.Materialize<CatalogRecord>(query.Expression, cancellationToken)
            : query.ToList();
        cancellationToken.ThrowIfCancellationRequested();
        return Enumerate(snapshot, cancellationToken);

        static async IAsyncEnumerable<CatalogRecord> Enumerate(IReadOnlyList<CatalogRecord> records,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            await foreach (var record in records.ToAsyncEnumerable().WithCancellation(cancellationToken))
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return record;
            }
        }
    }

    /// <summary>Creates a query whose filters, ordering, and paging run in the catalog store.</summary>
    /// <remarks>
    /// Supported fields are Id, Name, ParentId, Status, Size, and ChildrenCount.
    /// Filter with equality, numeric comparisons, and Boolean combinations using constants or captured fields.
    /// Text comparisons are case-sensitive. Apply filters and ordering before paging. A final Select can return
    /// a single supported field. Count, LongCount, and Any execute in the catalog store.
    /// Unsupported expressions throw <see cref="NotSupportedException"/> when executed.
    /// Use <see cref="CatalogQueryExtensions.ToListAsync{T}"/> for asynchronous materialization.
    /// </remarks>
    IQueryable<CatalogRecord> QueryDocuments();

    /// <summary>Atomically replaces the catalog after the input stream has been consumed and validated.</summary>
    /// <remarks>Only the host's catalog load workflow can replace the catalog.</remarks>
    Task ReplaceDocumentsAsync(IAsyncEnumerable<CatalogRecord> documents,
        CancellationToken cancellationToken = default);

    /// <summary>Inserts or updates the source record with the supplied ID within the token's folder.</summary>
    /// <remarks>
    /// SkyCD controls the resulting catalog ID and parent. Committed inserts enter the metadata pipeline
    /// when collection is enabled.
    /// Upserting the registered folder's own ID as a folder record updates its supplied plugin properties.
    /// SkyCD protects declared secrets and preserves the folder's placement and host-managed settings.
    /// A null property value removes that property.
    /// </remarks>
    Task UpsertAsync(ICatalogMediaToken token, CatalogRecord record, CancellationToken cancellationToken = default);

    /// <summary>Removes the source record with the supplied ID from the token's folder.</summary>
    Task DeleteAsync(ICatalogMediaToken token, string sourceRecordId,
        CancellationToken cancellationToken = default);
}
