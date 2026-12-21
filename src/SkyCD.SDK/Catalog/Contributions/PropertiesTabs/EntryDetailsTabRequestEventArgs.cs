using System;

namespace SkyCD.SDK.Catalog.Contributions.PropertiesTabs;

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
