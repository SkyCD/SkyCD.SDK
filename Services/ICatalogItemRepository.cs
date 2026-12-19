using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Services;

/// <summary>Provides item access and authorized mutations for a specific catalog.</summary>
public interface ICatalogItemRepository : ICatalogItemReadRepository
{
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
