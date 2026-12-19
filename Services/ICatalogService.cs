using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Services;

/// <summary>Provides access to the catalogs available to a plugin.</summary>
public interface ICatalogService
{
    /// <summary>Gets the catalog bound to the supplied identifier.</summary>
    /// <remarks>
    /// Omit the identifier to obtain the application's current catalog. A named identifier opens or creates
    /// isolated working storage. Reusing an identifier opens the same catalog; disposing a named catalog retains its data.
    /// </remarks>
    ICatalog GetCatalog(string? catalogId = null);

    /// <summary>Creates a temporary catalog whose working storage is deleted on disposal.</summary>
    ICatalog CreateTemporaryCatalog();

    /// <summary>Selects the entry with this ID in its parent folder in the Contents view.</summary>
    /// <returns>True when the entry was selected. Hosts without a Contents view return false.</returns>
    Task<bool> SelectItemAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(false);
    }
}
