using System.IO;
using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>The SSH host key is unknown or changed and must be confirmed before connecting.</summary>
public sealed class RemoteHostKeyException(string target, string fingerprint, bool changed) : IOException(
    changed
        ? RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.HostKeyChanged, target, fingerprint)
        : RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.HostKeyUnknown, target, fingerprint))
{
    /// <summary>The server whose host key was checked.</summary>
    public string Target { get; } = target;

    /// <summary>The host key fingerprint reported by the server.</summary>
    public string Fingerprint { get; } = fingerprint;

    /// <summary>True when a previously trusted host key changed.</summary>
    public bool Changed { get; } = changed;
}
