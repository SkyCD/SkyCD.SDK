using System;
using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>The TLS certificate presented by the server could not be validated.</summary>
/// <param name="target">The server whose certificate failed validation.</param>
/// <param name="innerException">The underlying validation failure, when one exists.</param>
public sealed class RemoteCertificateValidationException(string target, Exception? innerException = null)
    : RemoteTlsException(
        target,
        RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.CertificateValidationFailed, target),
        innerException)
{
}
