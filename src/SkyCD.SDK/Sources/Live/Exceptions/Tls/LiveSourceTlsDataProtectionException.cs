using System;
using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Tls;

/// <summary>The server rejected the protected data channel.</summary>
/// <param name="target">The server that rejected protection.</param>
/// <param name="innerException">The underlying transport failure, when one exists.</param>
public sealed class LiveSourceTlsDataProtectionException(string target, Exception? innerException = null)
    : LiveSourceTlsException(
        target,
        LiveSourceMessages.Format(LiveSourceMessageKeys.TlsDataProtectionRejected, target),
        innerException)
{
}
