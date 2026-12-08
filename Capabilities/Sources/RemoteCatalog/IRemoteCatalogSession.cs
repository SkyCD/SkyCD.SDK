using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>An open remote catalog connection that lists directories.</summary>
public interface IRemoteCatalogSession : IDisposable
{
    /// <summary>Lists the entries of one directory.</summary>
    /// <param name="path">Absolute directory path inside the remote server.</param>
    /// <returns>The entries reported by the server; directories and files are both included.</returns>
    IReadOnlyList<RemoteEntry> ListDirectory(string path);

    /// <summary>
    /// Returns updated credentials for the host to store with the source after a successful scan.
    /// A null result keeps the original connection unchanged.
    /// </summary>
    RemoteCredentials? GetCredentialsForStorage() => null;
}
