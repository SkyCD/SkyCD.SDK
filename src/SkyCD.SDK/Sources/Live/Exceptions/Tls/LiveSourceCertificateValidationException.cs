using System;
using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Tls;

/// <summary>The TLS certificate presented by the server could not be validated.</summary>
/// <param name="target">The server whose certificate failed validation.</param>
/// <param name="innerException">The underlying validation failure, when one exists.</param>
public sealed class LiveSourceCertificateValidationException(string target, Exception? innerException = null)
    : LiveSourceTlsException(
        target,
        LiveSourceMessages.Format(LiveSourceMessageKeys.CertificateValidationFailed, target),
        innerException)
{
}
