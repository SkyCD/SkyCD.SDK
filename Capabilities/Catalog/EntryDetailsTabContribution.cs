using System;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// A per-entry tab a catalog feature plugin can embed in the host's Properties dialog. The host decides
/// where to render it; a headless host can accept the contribution without ever creating UI.
/// </summary>
public sealed class EntryDetailsTabContribution
{
    private readonly Func<ICatalogItemPropertiesTab> createTab;

    /// <summary>Creates a contribution with a factory for a read-only or editable tab instance.</summary>
    public EntryDetailsTabContribution(string key, string title, int order, Func<ICatalogItemPropertiesTab> createTab)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(createTab);
        Key = key;
        Title = title;
        Order = order;
        this.createTab = createTab;
    }

    /// <summary>Gets the stable key the host uses to select this tab.</summary>
    public string Key { get; }

    /// <summary>Gets the localized tab header.</summary>
    public string Title { get; }

    /// <summary>Gets the ordering hint used across contributors.</summary>
    public int Order { get; }

    /// <summary>Creates the tab instance; the host owns the returned instance and disposes it.</summary>
    public ICatalogItemPropertiesTab CreateTab() => createTab();
}

/// <summary>
/// Raised when a feature plugin asks the host to open an entry's Properties dialog on one of its tabs.
/// </summary>
public sealed class EntryDetailsTabRequestEventArgs : EventArgs
{
    /// <summary>Creates a request for <paramref name="entryId"/> and <paramref name="tabKey"/>.</summary>
    public EntryDetailsTabRequestEventArgs(string entryId, string tabKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entryId);
        ArgumentException.ThrowIfNullOrWhiteSpace(tabKey);
        EntryId = entryId;
        TabKey = tabKey;
    }

    /// <summary>Gets the entry whose Properties dialog should open.</summary>
    public string EntryId { get; }

    /// <summary>Gets the contributing tab key that should be selected.</summary>
    public string TabKey { get; }
}
