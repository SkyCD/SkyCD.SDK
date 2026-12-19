using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Properties;

namespace SkyCD.SDK.Services;

/// <summary>Provides document access and authorized mutations for a specific catalog.</summary>
/// <remarks>Dispose the repository to release access to its catalog. Temporary catalog storage is deleted on disposal.</remarks>
public interface ICatalogRepository : ICatalogReadRepository, IDisposable
{
    /// <summary>Gets the opaque identifier of the catalog bound to this repository.</summary>
    string Id { get; }

    /// <summary>Gets a snapshot of the catalog-level properties.</summary>
    /// <remarks>Catalog properties travel with the catalog and are distinct from each entry's properties.</remarks>
    PropertiesCollection Properties { get; }

    /// <summary>Replaces the catalog-level properties with a snapshot.</summary>
    /// <remarks>
    /// The host protects declared secrets and preserves values with no active model provider.
    /// Plugins may update properties on the catalogs they own.
    /// </remarks>
    Task SavePropertiesAsync(PropertiesCollection properties,
        CancellationToken cancellationToken = default);

    /// <summary>Atomically replaces the catalog after the input stream has been consumed and validated.</summary>
    /// <remarks>The host authorizes replacement according to catalog ownership. Plugins may replace temporary catalogs they own.</remarks>
    Task ReplaceDocumentsAsync(IAsyncEnumerable<CatalogRecord> documents,
        CancellationToken cancellationToken = default);

    /// <summary>Inserts or updates the source record with the supplied ID within the token's folder.</summary>
    /// <remarks>
    /// SkyCD controls the resulting catalog ID and parent. Committed inserts enter the metadata pipeline
    /// when collection is enabled.
    /// Upserting the registered folder's own ID as a folder record updates the supplied fields within
    /// its nested live source configuration.
    /// SkyCD protects declared secrets and preserves the folder's placement and host-managed settings.
    /// A null configuration field value removes that field.
    /// </remarks>
    Task UpsertAsync(ICatalogMediaToken token, CatalogRecord record, CancellationToken cancellationToken = default);

    /// <summary>Removes the source record with the supplied ID from the token's folder.</summary>
    Task DeleteAsync(ICatalogMediaToken token, string sourceRecordId,
        CancellationToken cancellationToken = default);
}
