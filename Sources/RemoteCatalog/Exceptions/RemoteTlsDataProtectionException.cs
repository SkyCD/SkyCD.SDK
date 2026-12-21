using System;
using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>The server rejected the protected data channel.</summary>
/// <param name="target">The server that rejected protection.</param>
/// <param name="innerException">The underlying transport failure, when one exists.</param>
public sealed class RemoteTlsDataProtectionException(string target, Exception? innerException = null)
    : RemoteTlsException(
        target,
        RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.TlsDataProtectionRejected, target),
        innerException)
{
}
