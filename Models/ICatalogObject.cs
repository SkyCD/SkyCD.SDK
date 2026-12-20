using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Properties;

namespace SkyCD.SDK.Models;

/// <summary>Provides persisted properties for a catalog object that can save its property changes.</summary>
/// <remarks>
/// Catalogs and catalog items implement this contract. An item that is not owned by a writable host catalog
/// rejects <see cref="SaveAsync"/> with <see cref="System.NotSupportedException"/>.
/// </remarks>
public interface ICatalogObject : IModel
{
    /// <summary>Gets the opaque identifier of the catalog object.</summary>
    string Id { get; }

    /// <summary>Gets a snapshot of the object's properties.</summary>
    PropertiesCollection Properties { get; }

    /// <summary>Persists property changes for this catalog object.</summary>
    /// <remarks>
    /// For a catalog, the current catalog-level properties replace the editable catalog values. For an item,
    /// only changed properties are written; other item snapshot fields remain read-only.
    /// The host protects declared secrets and preserves values with no active model provider.
    /// </remarks>
    Task SaveAsync(CancellationToken cancellationToken = default);
}
