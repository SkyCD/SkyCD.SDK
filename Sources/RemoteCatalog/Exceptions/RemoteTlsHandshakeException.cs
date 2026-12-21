using System;
using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>The TLS handshake with the server failed.</summary>
/// <param name="target">The server whose handshake failed.</param>
/// <param name="innerException">The underlying transport failure, when one exists.</param>
public sealed class RemoteTlsHandshakeException(string target, Exception? innerException = null)
    : RemoteTlsException(
        target,
        RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.TlsHandshakeFailed, target),
        innerException)
{
}
