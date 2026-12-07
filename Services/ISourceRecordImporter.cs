using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Sources;

namespace SkyCD.SDK.Services;

/// <summary>Constructor-injected service for importing generic source records independently of file capture.</summary>
public interface ISourceRecordImporter
{
    /// <summary>Gets the writable catalog path, or null when no writable catalog is available.</summary>
    string? CatalogPath { get; }

    /// <summary>Imports records after checking the expected catalog and paths, deduplicating by catalog, source and record identifier.</summary>
    Task ImportAsync(SourceRecordImport request, CancellationToken cancellationToken = default);

    /// <summary>Reads only host-owned source state folders from the expected catalog, not ordinary folders.</summary>
    /// <remarks>
    /// The host validates the catalog path against catalog switches and transparently reads protected
    /// properties declared through <see cref="SkyCD.SDK.Capabilities.IHasSecretProperties"/>.
    /// Locked encrypted fields must fail closed: fail the read rather than returning ciphertext,
    /// empty values or a partial configuration that could overwrite protected state.
    /// </remarks>
    Task<IReadOnlyList<SourceFolderState>> ReadFoldersAsync(string catalogPath, CancellationToken cancellationToken = default);

    /// <summary>Creates or updates a host-owned source state folder in the expected writable catalog.</summary>
    /// <remarks>
    /// The host validates the catalog path against catalog switches. State is stored as ordinary entry
    /// properties, with transparent protection for names declared through
    /// <see cref="SkyCD.SDK.Capabilities.IHasSecretProperties"/>; no separate secret store is used.
    /// Replaces the folder's custom-property state with the supplied properties while retaining host
    /// source identity. Empty properties clear saved configuration without deleting imported content.
    /// The host must fail closed if required protection is unavailable, never persisting secrets as plaintext.
    /// </remarks>
    Task SaveFolderAsync(string catalogPath, SourceFolderState folder, CancellationToken cancellationToken = default);
}
