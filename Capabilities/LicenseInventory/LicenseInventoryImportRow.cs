using System;

namespace SkyCD.SDK.Capabilities.LicenseInventory;

/// <summary>An input row parsed from a license inventory import file.</summary>
public sealed record LicenseInventoryImportRow
{
    /// <summary>Product name or provider product code.</summary>
    public string? Product { get; init; }

    /// <summary>Number of seats supplied by the import.</summary>
    public int Seats { get; init; } = 1;

    /// <summary>License expiry date, when supplied.</summary>
    public DateTimeOffset? ExpiresUtc { get; init; }

    /// <summary>Subscription renewal date, when supplied.</summary>
    public DateTimeOffset? RenewsUtc { get; init; }

    /// <summary>Optional notes supplied in the import.</summary>
    public string? Notes { get; init; }
}
