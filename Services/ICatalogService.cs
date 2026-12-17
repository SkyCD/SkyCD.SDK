using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Services;

/// <summary>Manages access to independently opened catalogs.</summary>
/// <remarks>The inherited repository access represents the active catalog during migration.</remarks>
public interface ICatalogService : ICatalogRepository
{
    Guid ICatalogRepository.Id => ActiveCatalog?.Id ?? Guid.Empty;
    string? ICatalogRepository.Path => OpenedCatalogPath;
    bool ICatalogRepository.IsTemporary => false;

    /// <summary>Gets the repository bound to the currently displayed catalog, if available.</summary>
    ICatalogRepository? ActiveCatalog => null;

    /// <summary>Gets the catalog repositories accessible to this caller.</summary>
    IReadOnlyList<ICatalogRepository> Catalogs => ActiveCatalog is { } catalog ? [catalog] : [];

    /// <summary>Opens a catalog file and returns its repository without changing the displayed catalog.</summary>
    Task<ICatalogRepository> OpenCatalogAsync(string path, CancellationToken cancellationToken = default) =>
        Task.FromException<ICatalogRepository>(new NotSupportedException("Opening additional catalogs is not supported by this host."));

    /// <summary>Creates an isolated temporary catalog owned by the caller and returns its repository.</summary>
    Task<ICatalogRepository> CreateTemporaryCatalogAsync(CancellationToken cancellationToken = default) =>
        Task.FromException<ICatalogRepository>(new NotSupportedException("Temporary catalogs are not supported by this host."));

    /// <summary>Releases the catalog associated with a repository opened or created by this caller.</summary>
    Task CloseCatalogAsync(ICatalogRepository catalog, CancellationToken cancellationToken = default) =>
        Task.FromException(new NotSupportedException("Closing additional catalogs is not supported by this host."));

    /// <summary>Gets the path of the active saved catalog, or null if none is available.</summary>
    string? OpenedCatalogPath { get; }

    /// <summary>Selects the entry with this ID in its parent folder in the Contents view.</summary>
    /// <returns>True when the entry was selected. Hosts without a Contents view return false.</returns>
    Task<bool> SelectItemAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(false);
    }
}
