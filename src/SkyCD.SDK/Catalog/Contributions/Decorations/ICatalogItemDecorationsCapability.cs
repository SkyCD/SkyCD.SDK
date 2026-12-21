using System.Collections.Generic;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.Catalog.Contributions.Decorations;

/// <summary>Contributes declarative decorations evaluated for each catalog item.</summary>
public interface ICatalogItemDecorationsCapability : IPluginCapability
{
    /// <summary>Gets the catalog item decorations this plugin contributes.</summary>
    IReadOnlyCollection<ICatalogItemDecoration> CatalogItemDecorations { get; }
}
