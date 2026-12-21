using System;
using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Tls;

/// <summary>The server rejected the TLS upgrade.</summary>
/// <param name="target">The server that rejected the upgrade.</param>
/// <param name="innerException">The underlying transport failure, when one exists.</param>
public sealed class LiveSourceTlsUpgradeException(string target, Exception? innerException = null)
    : LiveSourceTlsException(
        target,
        LiveSourceMessages.Format(LiveSourceMessageKeys.TlsUpgradeRejected, target),
        innerException)
{
}
