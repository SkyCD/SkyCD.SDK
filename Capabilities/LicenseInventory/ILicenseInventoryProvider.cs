using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.LicenseInventory;

/// <summary>Normalizes an import for a provider supported by License Inventory.</summary>
public interface ILicenseInventoryProvider
{
    /// <summary>Provider name accepted by the sync command.</summary>
    string ProviderId { get; }

    /// <summary>Provider name displayed in command output.</summary>
    string DisplayName { get; }

    /// <summary>Produces license and subscription entries for the supplied input rows.</summary>
    IReadOnlyList<LicenseInventoryEntry> Normalize(IReadOnlyList<LicenseInventoryImportRow> rows);
}
