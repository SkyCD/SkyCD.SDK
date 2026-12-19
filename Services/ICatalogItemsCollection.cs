using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Extensions;

namespace SkyCD.SDK.Services;

/// <summary>Queryable collection of items belonging to a catalog.</summary>
public interface ICatalogItemsCollection : IQueryable<CatalogRecord>
{
    /// <summary>Finds a single item by catalog ID.</summary>
    /// <remarks>The lookup runs in the catalog store and does not load the full catalog.</remarks>
    CatalogRecord? FindById(string id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return this.Where(record => record.Id == id).Take(1).ToList().SingleOrDefault();
    }

    /// <summary>Finds a single item by catalog ID asynchronously.</summary>
    /// <remarks>The lookup runs in the catalog store and does not load the full catalog.</remarks>
    async Task<CatalogRecord?> FindByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(id);
        cancellationToken.ThrowIfCancellationRequested();
        return await Task.Run(() => this.Where(record => record.Id == id).Take(1).ToList().SingleOrDefault(),
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Captures the items of this catalog when called and returns their forward-only stream.</summary>
    /// <remarks>Changes to the catalog after this call do not affect the returned records.</remarks>
    IAsyncEnumerable<CatalogRecord> ReadDocumentsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = this.AsEnumerable().Select(CheckCancellation).ToList();
        cancellationToken.ThrowIfCancellationRequested();
        return snapshot.ToAsyncEnumerable().Select(CheckCancellation);

        CatalogRecord CheckCancellation(CatalogRecord record)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return record;
        }
    }

    /// <summary>Atomically replaces the catalog items after the input stream has been consumed and validated.</summary>
    /// <remarks>The host authorizes replacement according to catalog ownership. Plugins may replace temporary catalogs they own.</remarks>
    Task ReplaceDocumentsAsync(IAsyncEnumerable<CatalogRecord> documents,
        CancellationToken cancellationToken = default);

    /// <summary>Inserts or updates the source item with the supplied ID within the token's folder.</summary>
    /// <remarks>
    /// SkyCD controls the resulting catalog ID and parent. Committed inserts enter the metadata pipeline
    /// when collection is enabled.
    /// Upserting the registered folder's own ID as a folder item updates the supplied fields within
    /// its nested live source configuration.
    /// SkyCD protects declared secrets and preserves the folder's placement and host-managed settings.
    /// A null configuration field value removes that field.
    /// </remarks>
    Task UpsertAsync(ICatalogMediaToken token, CatalogRecord record, CancellationToken cancellationToken = default);

    /// <summary>Removes the source item with the supplied ID from the token's folder.</summary>
    Task DeleteAsync(ICatalogMediaToken token, string sourceRecordId,
        CancellationToken cancellationToken = default);
}
