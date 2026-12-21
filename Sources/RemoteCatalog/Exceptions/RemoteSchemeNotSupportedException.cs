using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>No connector is registered for the requested URI scheme.</summary>
public sealed class RemoteSchemeNotSupportedException(string scheme)
    : System.NotSupportedException(
        RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.SchemeNotSupported, scheme))
{
    /// <summary>The URI scheme that has no registered connector.</summary>
    public string Scheme { get; } = scheme;
}
