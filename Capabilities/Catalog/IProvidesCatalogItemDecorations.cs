using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Contributes declarative decorations evaluated for each catalog item.</summary>
public interface IProvidesCatalogItemDecorations : IPluginCapability, INotifyCatalogDataChanged
{
    /// <summary>Gets the catalog item decorations this plugin contributes.</summary>
    IReadOnlyCollection<ICatalogItemDecoration> CatalogItemDecorations { get; }
}
