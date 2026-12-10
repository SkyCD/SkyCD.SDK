namespace SkyCD.SDK.Capabilities.LicenseInventory;

/// <summary>Distinguishes license inventory entries from subscriptions.</summary>
public enum LicenseInventoryEntryKind
{
    /// <summary>A license with an optional expiry date.</summary>
    License,

    /// <summary>A subscription with an optional renewal date.</summary>
    Subscription
}
