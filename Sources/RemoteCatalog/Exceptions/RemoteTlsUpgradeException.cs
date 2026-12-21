using System;
using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>The server rejected the TLS upgrade.</summary>
/// <param name="target">The server that rejected the upgrade.</param>
/// <param name="innerException">The underlying transport failure, when one exists.</param>
public sealed class RemoteTlsUpgradeException(string target, Exception? innerException = null)
    : RemoteTlsException(
        target,
        RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.TlsUpgradeRejected, target),
        innerException)
{
}
