using System;
using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Tls;

/// <summary>The TLS handshake with the server failed.</summary>
/// <param name="target">The server whose handshake failed.</param>
/// <param name="innerException">The underlying transport failure, when one exists.</param>
public sealed class LiveSourceTlsHandshakeException(string target, Exception? innerException = null)
    : LiveSourceTlsException(
        target,
        LiveSourceMessages.Format(LiveSourceMessageKeys.TlsHandshakeFailed, target),
        innerException)
{
}
