using System;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Notifies the host when plugin-owned catalog contribution data changes.</summary>
public interface INotifyCatalogDataChanged
{
    /// <summary>Raised when the host should re-query the plugin's decorations and details columns.</summary>
    event EventHandler? DataChanged;
}
