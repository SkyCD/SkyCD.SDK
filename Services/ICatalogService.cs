using System;
using System.Collections.Generic;
using System.Linq;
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
        var snapshot = QueryDocuments().AsEnumerable().Select(CheckCancellation).ToList();
        cancellationToken.ThrowIfCancellationRequested();
        return snapshot.ToAsyncEnumerable().Select(CheckCancellation);

        CatalogRecord CheckCancellation(CatalogRecord record)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return record;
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

    /// <summary>Gets a single record from the active catalog, or null if the record is unavailable.</summary>
    /// <remarks>The returned record omits protected properties, like the document stream.</remarks>
    async Task<CatalogRecord?> GetDocumentAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var results = await QueryDocuments().Where(record => record.Id == id).Take(1)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        return results.SingleOrDefault();
    }

    /// <summary>
    /// Opens a plugin-owned text property on an entry in the active catalog, including an unsaved catalog.
    /// A null result means the entry or a writable catalog is unavailable.
    /// </summary>
    /// <param name="entryId">The catalog entry ID.</param>
    /// <param name="name">A lower snake case name scoped to the calling plugin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="NotSupportedException">This host does not support editing plugin-owned entry properties.</exception>
    Task<ICatalogItemProperty?> OpenItemPropertyAsync(string entryId, string name, CancellationToken cancellationToken = default) =>
        Task.FromException<ICatalogItemProperty?>(new NotSupportedException());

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
