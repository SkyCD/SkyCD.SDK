using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Storage;

namespace SkyCD.SDK.Services;

/// <summary>Provides access to the catalog repositories available to a plugin.</summary>
public interface ICatalogService
{
    /// <summary>Gets the catalog repository bound to the supplied identifier.</summary>
    /// <remarks>
    /// Omit the identifier to obtain the application's current catalog. A named identifier opens or creates
    /// isolated working storage. Reusing an identifier opens the same catalog; disposing a named repository retains its data.
    /// </remarks>
    ICatalogRepository GetCatalogRepository(string? catalogId = null);

    /// <summary>Creates a temporary catalog repository whose working storage is deleted on disposal.</summary>
    ICatalogRepository CreateTemporaryCatalogRepository();

    /// <summary>Gets a catalog-scoped collection by name, including collections retained from earlier catalog layouts.</summary>
    /// <returns>The collection, or null when no such collection exists for the current catalog.</returns>
    IPluginCollection? OpenCatalogCollection(string name) => null;

    /// <summary>Selects the entry with this ID in its parent folder in the Contents view.</summary>
    /// <returns>True when the entry was selected. Hosts without a Contents view return false.</returns>
    Task<bool> SelectItemAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(false);
    }
}
