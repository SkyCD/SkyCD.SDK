using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Accounts;

/// <summary>Updated folder contents and the protected connection to save with them.</summary>
public sealed record AccountCatalogRefresh(AccountSessionStatus Status, string EncryptedConnection,
    IReadOnlyDictionary<string, AccountCatalogProduct> Products);
