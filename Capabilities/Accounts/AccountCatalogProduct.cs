using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Accounts;

/// <summary>The license and downloadable files for one owned product.</summary>
public sealed record AccountCatalogProduct(string? SerialNumber, IReadOnlyList<AccountCatalogDownload> Downloads);
