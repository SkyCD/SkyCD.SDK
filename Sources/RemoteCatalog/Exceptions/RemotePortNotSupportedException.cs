using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>The connector does not support the requested port.</summary>
public sealed class RemotePortNotSupportedException(string scheme, int requestedPort, int defaultPort)
    : System.NotSupportedException(RemoteCatalogMessages.Format(
        RemoteCatalogMessageKeys.PortNotSupported, scheme.ToUpperInvariant(), requestedPort, defaultPort))
{
}
