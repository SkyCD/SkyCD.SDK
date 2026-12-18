using System.Collections.Generic;
using SkyCD.SDK.Services;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// Supplies plugin-owned catalog-level metadata sections that the host writes into saved and exported
/// catalog files.
/// </summary>
public interface ICatalogMetadataProvider : IPluginCapability
{
    /// <summary>Gets metadata sections for the given catalog id.</summary>
    /// <param name="catalogId">The working catalog identifier reported by <see cref="ICatalogRepository.Id"/>.</param>
    /// <returns>Metadata sections keyed by section name; values must be serializable with the host's default JSON conventions.</returns>
    IReadOnlyDictionary<string, object?> GetCatalogMetadata(string catalogId);
}
