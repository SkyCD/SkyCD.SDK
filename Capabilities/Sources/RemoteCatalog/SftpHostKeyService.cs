using System;
using System.Threading;

namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>
/// Host-key trust decisions for SFTP connections. Keys are verified against
/// <see cref="SftpHostKeyStore"/>; an unknown or changed key is never trusted implicitly.
/// </summary>
public sealed class SftpHostKeyService
{
    private readonly SftpHostKeyStore store;
    private readonly Func<string, int, CancellationToken, SftpHostKeyInfo> probe;

    /// <summary>Creates the service over a store and a probe callback.</summary>
    /// <param name="store">Store of confirmed keys.</param>
    /// <param name="probe">Reads the key the server currently presents.</param>
    public SftpHostKeyService(SftpHostKeyStore store, Func<string, int, CancellationToken, SftpHostKeyInfo> probe)
    {
        this.store = store ?? throw new ArgumentNullException(nameof(store));
        this.probe = probe ?? throw new ArgumentNullException(nameof(probe));
    }

    /// <summary>Compares a presented fingerprint with the confirmed record.</summary>
    /// <param name="host">Server host.</param>
    /// <param name="port">Server port.</param>
    /// <param name="fingerprint">Fingerprint presented by the server.</param>
    /// <returns>The trust state of the presented key.</returns>
    public SftpHostKeyState Evaluate(string host, int port, string fingerprint)
    {
        var record = store.Find(host, port);
        if (record is null)
        {
            return SftpHostKeyState.Unknown;
        }

        return string.Equals(record.Fingerprint, fingerprint, StringComparison.Ordinal)
            ? SftpHostKeyState.Trusted
            : SftpHostKeyState.Changed;
    }

    /// <summary>Finds the confirmed record for an endpoint.</summary>
    /// <param name="host">Server host.</param>
    /// <param name="port">Server port.</param>
    /// <returns>The confirmed record, or null.</returns>
    public SftpHostKeyRecord? Find(string host, int port) => store.Find(host, port);

    /// <summary>Reads the fingerprint the server currently presents. Never persists trust.</summary>
    /// <param name="host">Server host.</param>
    /// <param name="port">Server port.</param>
    /// <param name="cancellationToken">Cancels the probe.</param>
    /// <returns>The key presented by the server.</returns>
    public SftpHostKeyInfo FetchHostKey(string host, int port, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(host);
        cancellationToken.ThrowIfCancellationRequested();
        return probe(host, port, cancellationToken);
    }

    /// <summary>Records explicit user confirmation (or replacement) of a presented host key.</summary>
    /// <param name="host">Server host.</param>
    /// <param name="port">Server port.</param>
    /// <param name="key">Key the user confirmed.</param>
    public void Trust(string host, int port, SftpHostKeyInfo key) => store.Trust(host, port, key);
}
