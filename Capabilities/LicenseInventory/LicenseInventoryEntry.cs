using System;

namespace SkyCD.SDK.Capabilities.LicenseInventory;

/// <summary>A normalized entry supplied by a provider to License Inventory.</summary>
/// <param name="Id">Stable identifier used to update an existing entry.</param>
/// <param name="Provider">Provider recorded in the inventory.</param>
/// <param name="Product">Normalized product name.</param>
/// <param name="Kind">Whether this entry is a license or a subscription.</param>
/// <param name="Seats">Number of seats held.</param>
/// <param name="DateUtc">License expiry or subscription renewal date, when known.</param>
/// <param name="Notes">Optional notes carried into the inventory.</param>
public sealed record LicenseInventoryEntry(
    string Id,
    string Provider,
    string Product,
    LicenseInventoryEntryKind Kind,
    int Seats = 1,
    DateTimeOffset? DateUtc = null,
    string? Notes = null);
