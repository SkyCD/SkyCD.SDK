using System;
using System.Collections.Generic;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Contributes tabs to a catalog item's Properties dialog.</summary>
public interface IProvidesPropertiesTabs : IPluginCapability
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
