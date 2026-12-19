using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Extensions;
using SkyCD.SDK.Properties;

namespace SkyCD.SDK.Services;

/// <summary>Read-only access to the documents of a specific catalog.</summary>
public interface ICatalogReadRepository
{
    /// <summary>Gets a snapshot of the catalog-level properties.</summary>
    /// <remarks>Catalog properties travel with the catalog and are distinct from each entry's properties.</remarks>
    PropertiesCollection Properties { get; }

    /// <summary>Captures the records of this catalog when called and returns their forward-only stream.</summary>
    /// <remarks>Changes to the catalog after this call do not affect the returned records.</remarks>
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

    /// <summary>Gets a single record from the catalog, or null if the record is unavailable.</summary>
    /// <remarks>The returned record omits protected properties, like the document stream.</remarks>
    async Task<CatalogRecord?> GetDocumentAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var results = await QueryDocuments().Where(record => record.Id == id).Take(1)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        return results.SingleOrDefault();
    }
}
