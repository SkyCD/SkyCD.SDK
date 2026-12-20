using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Contributes details columns and advanced-search fields.</summary>
public interface IProvidesDetailsColumns : IPluginCapability, INotifyCatalogDataChanged
{
    /// <summary>Gets the details columns and search-only fields this plugin contributes.</summary>
    IReadOnlyList<IDetailsColumn> DetailsColumns { get; }
}
