using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Accounts;

/// <summary>An account session that provides catalog downloads and a reusable folder connection.</summary>
public interface IAccountCatalogSession : IAccountSession, IHasSecretProperties
{
    /// <summary>The provider identifier stored in folders belonging to this account service.</summary>
    string ProviderId { get; }

    /// <summary>Returns product details keyed by the owned product identifiers.</summary>
    Task<IReadOnlyDictionary<string, AccountCatalogProduct>> GetCatalogProductsAsync(string accountId,
        CancellationToken cancellationToken = default);

    /// <summary>Exports a protected connection for refreshing the imported folder.</summary>
    Task<string?> ExportFolderConnectionAsync(string accountId, CancellationToken cancellationToken);

    /// <summary>Refreshes a folder using its protected connection, independent of the current sign-in.</summary>
    Task<AccountCatalogRefresh?> RefreshFolderAsync(string accountId, string encryptedConnection,
        CancellationToken cancellationToken);

    /// <summary>Discards the interactive session for the imported account.</summary>
    Task EndImportSessionAsync(string accountId);
}
