using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Services;

/// <summary>Manages access to independently opened catalogs.</summary>
/// <remarks>The inherited repository access represents the active catalog during migration.</remarks>
public interface ICatalogService : ICatalogRepository
{
    /// <summary>Gets the currently displayed catalog, if available.</summary>
    ICatalog? ActiveCatalog => null;

    /// <summary>Gets the catalogs accessible to this caller.</summary>
    IReadOnlyList<ICatalog> Catalogs => ActiveCatalog is { } catalog ? [catalog] : [];

    /// <summary>Opens a catalog file without changing the displayed catalog.</summary>
    Task<ICatalog> OpenCatalogAsync(string path, CancellationToken cancellationToken = default) =>
        Task.FromException<ICatalog>(new NotSupportedException("Opening additional catalogs is not supported by this host."));

    /// <summary>Creates an isolated temporary catalog owned by the caller.</summary>
    Task<ICatalog> CreateTemporaryCatalogAsync(CancellationToken cancellationToken = default) =>
        Task.FromException<ICatalog>(new NotSupportedException("Temporary catalogs are not supported by this host."));

    /// <summary>Releases a catalog opened or created by this caller.</summary>
    Task CloseCatalogAsync(ICatalog catalog, CancellationToken cancellationToken = default) =>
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
