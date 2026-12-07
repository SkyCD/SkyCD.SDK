using System;
using System.Threading;

namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>Opens remote catalog sessions for one URI scheme.</summary>
public interface IRemoteCatalogConnector
{
    /// <summary>Lowercase URI scheme this connector serves.</summary>
    string Scheme { get; }

    /// <summary>Port used when the address does not specify one.</summary>
    int DefaultPort { get; }

    /// <summary>TLS mode this protocol defaults to; an address may override it.</summary>
    RemoteTlsMode DefaultTlsMode { get; }

    /// <summary>
    /// How this protocol compares paths for the shared visited-identity logic: Windows-like
    /// connectors are case-insensitive, server-defined connectors are not.
    /// </summary>
    StringComparer PathComparer { get; }

    /// <summary>
    /// An image the host renders next to this scheme, or null to use a generic fallback.
    /// </summary>
    /// <remarks>
    /// Desktop hosts treat this as an Avalonia <c>IImage</c> and bind it directly to an image
    /// control on the UI thread. The contract stays <see cref="object"/> so the SDK need not take
    /// a UI-framework dependency, mirroring <c>IRemoteConnectionUiCapability.CreateConnectionFields</c>.
    /// </remarks>
    object? Icon => null;

    /// <summary>Normalizes an address path to the connector's canonical form.</summary>
    /// <param name="path">Raw path from the address, or null.</param>
    /// <returns>The normalized absolute path.</returns>
    string NormalizePath(string? path);

    /// <summary>Checks that the supplied credentials are complete enough to attempt a connection.</summary>
    /// <param name="credentials">Credentials entered by the user.</param>
    /// <returns>True when the connector can attempt to connect.</returns>
    bool CanConfirmCredentials(RemoteCredentials credentials);

    /// <summary>Resolves the credentials into the effective username and password pair.</summary>
    /// <param name="credentials">Credentials entered by the user.</param>
    /// <returns>The effective username and password.</returns>
    (string Username, string Password) ResolveCredentials(RemoteCredentials credentials);

    /// <summary>Creates the typed exception describing a failed connection attempt.</summary>
    /// <param name="location">Address that failed.</param>
    /// <param name="cause">Underlying transport exception, when one exists.</param>
    /// <param name="detail">Optional sanitized detail appended to the message.</param>
    /// <returns>A connector-specific connection exception.</returns>
    RemoteConnectionException ConnectionFailed(RemoteLocation location, Exception? cause = null, string? detail = null);

    /// <summary>Opens a session for one remote location.</summary>
    /// <param name="location">Parsed remote address.</param>
    /// <param name="credentials">Credentials to authenticate with.</param>
    /// <param name="cancellationToken">Cancels the connection attempt.</param>
    /// <returns>An open session that the caller disposes.</returns>
    IRemoteCatalogSession Connect(RemoteLocation location, RemoteCredentials credentials, CancellationToken cancellationToken);
}
