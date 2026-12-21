namespace SkyCD.SDK.Catalog.Contributions.PropertiesTabs;

/// <summary>A per-entry tab contributed to the host's Properties dialog.</summary>
public interface ICatalogItemPropertiesTab
{
    /// <summary>Gets the non-empty stable key the host uses to select and de-duplicate the tab.</summary>
    string Key { get; }

    /// <summary>Gets the non-empty localized tab header.</summary>
    string Title { get; }

    /// <summary>Gets the relative order among plugin tabs.</summary>
    int Order => 0;

    /// <summary>Creates an isolated instance for a Properties session. The host owns and disposes it.</summary>
    ICatalogItemPropertiesTabInstance CreateTab();
}
