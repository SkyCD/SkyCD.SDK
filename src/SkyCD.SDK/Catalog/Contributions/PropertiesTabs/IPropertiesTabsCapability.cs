using System;
using System.Collections.Generic;
using SkyCD.SDK.Catalog.Items;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.Catalog.Contributions.PropertiesTabs;

/// <summary>Contributes tabs to a catalog item's Properties dialog.</summary>
public interface IPropertiesTabsCapability : IPluginCapability
{
    /// <summary>Raised when the plugin wants the host to open the item's Properties dialog on one of its tabs.</summary>
    event EventHandler<EntryDetailsTabRequestEventArgs>? DetailsTabRequested
    {
        add { }
        remove { }
    }

    /// <summary>Gets the tabs this plugin contributes for the item, or an empty list when none apply.</summary>
    IReadOnlyList<ICatalogItemPropertiesTab> GetEntryDetailsTabs(CatalogItem entry);
}
