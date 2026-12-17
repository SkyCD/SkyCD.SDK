using System;
using System.Collections.Generic;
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

    /// <summary>Gets the catalog repositories accessible to this caller.</summary>
    IReadOnlyList<ICatalogRepository> CatalogRepositories => [GetCatalogRepository()];

    /// <summary>Selects the entry with this ID in its parent folder in the Contents view.</summary>
    /// <returns>True when the entry was selected. Hosts without a Contents view return false.</returns>
    Task<bool> SelectItemAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(false);
    }
}
