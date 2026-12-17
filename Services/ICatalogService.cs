using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using SkyCD.SDK.Capabilities.Catalog;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Services;

/// <summary>Provides access to the catalog repositories available to a plugin.</summary>
/// <remarks>The inherited repository access represents the application catalog during migration.</remarks>
public interface ICatalogService : ICatalogRepository
{
    string ICatalogRepository.Id => string.Empty;
    void IDisposable.Dispose() { }

    /// <summary>Gets the catalog repository bound to the supplied identifier.</summary>
    /// <remarks>
    /// Omit the identifier to obtain the application's current catalog. A named identifier opens or creates
    /// isolated working storage. Reusing an identifier opens the same catalog; disposing a named repository retains its data.
    /// </remarks>
    ICatalogRepository GetCatalogRepository(string? catalogId = null) => catalogId is null
        ? this
        : throw new NotSupportedException("Named catalogs are not supported by this host.");

    /// <summary>Creates a temporary catalog repository whose working storage is deleted on disposal.</summary>
    ICatalogRepository CreateTemporaryCatalogRepository() =>
        throw new NotSupportedException("Temporary catalogs are not supported by this host.");

    // Keep the original interface slots during the plugin migration. Precompiled plugins resolve these
    // signatures on ICatalogService even though the document access contracts now live on repositories.
    /// <inheritdoc cref="ICatalogReadRepository.QueryDocuments"/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    new IQueryable<CatalogRecord> QueryDocuments();

    /// <inheritdoc cref="ICatalogReadRepository.ReadDocumentsAsync"/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    new IAsyncEnumerable<CatalogRecord> ReadDocumentsAsync(CancellationToken cancellationToken = default) =>
        ((ICatalogReadRepository)this).ReadDocumentsAsync(cancellationToken);

    /// <inheritdoc cref="ICatalogReadRepository.GetDocumentAsync"/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    new Task<CatalogRecord?> GetDocumentAsync(string id, CancellationToken cancellationToken = default) =>
        ((ICatalogReadRepository)this).GetDocumentAsync(id, cancellationToken);

    /// <inheritdoc cref="ICatalogRepository.ReplaceDocumentsAsync"/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    new Task ReplaceDocumentsAsync(IAsyncEnumerable<CatalogRecord> documents, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="ICatalogRepository.UpsertAsync"/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    new Task UpsertAsync(ICatalogMediaToken token, CatalogRecord record, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="ICatalogRepository.DeleteAsync"/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    new Task DeleteAsync(ICatalogMediaToken token, string sourceRecordId, CancellationToken cancellationToken = default);

    /// <summary>Selects the entry with this ID in its parent folder in the Contents view.</summary>
    /// <returns>True when the entry was selected. Hosts without a Contents view return false.</returns>
    Task<bool> SelectItemAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(false);
    }
}
