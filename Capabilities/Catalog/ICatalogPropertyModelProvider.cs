using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// Declares catalog properties that the host converts between their stored property graph and a
/// plugin-defined model type.
/// </summary>
/// <remarks>
/// Registrations only apply while the providing plugin is loaded and enabled. Stored values for keys
/// with no active provider are left untouched, so catalogs stay lossless when a plugin is disabled,
/// absent or uninstalled.
/// </remarks>
public interface ICatalogPropertyModelProvider : IPluginCapability
{
    /// <summary>Gets the catalog property models registered by the plugin.</summary>
    IReadOnlyCollection<CatalogPropertyModel> PropertyModels { get; }
}
