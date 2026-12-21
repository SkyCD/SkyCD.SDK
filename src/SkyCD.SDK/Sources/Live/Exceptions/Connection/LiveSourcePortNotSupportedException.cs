using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Connection;

/// <summary>The connector does not support the requested port.</summary>
public sealed class LiveSourcePortNotSupportedException(string scheme, int requestedPort, int defaultPort)
    : System.NotSupportedException(LiveSourceMessages.Format(
        LiveSourceMessageKeys.PortNotSupported, scheme.ToUpperInvariant(), requestedPort, defaultPort))
{
}
