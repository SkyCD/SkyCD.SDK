using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Properties;

namespace SkyCD.SDK.Services;

/// <summary>Provides catalog-level access and authorized mutations for a specific catalog.</summary>
/// <remarks>Dispose the repository to release access to its catalog and items. Temporary catalog storage is deleted on disposal.</remarks>
public interface ICatalogRepository : IDisposable
{
    /// <summary>Gets the opaque identifier of the catalog bound to this repository.</summary>
    string Id { get; }

    /// <summary>Gets a snapshot of the catalog-level properties.</summary>
    /// <remarks>Catalog properties travel with the catalog and are distinct from each item's properties.</remarks>
    PropertiesCollection Properties { get; }

    /// <summary>Gets the repository for the items in this catalog.</summary>
    ICatalogItemRepository Items { get; }

    /// <summary>Replaces the catalog-level properties with a snapshot.</summary>
    /// <remarks>
    /// The host protects declared secrets and preserves values with no active model provider.
    /// Plugins may update properties on the catalogs they own.
    /// </remarks>
    Task SavePropertiesAsync(PropertiesCollection properties,
        CancellationToken cancellationToken = default);
}
