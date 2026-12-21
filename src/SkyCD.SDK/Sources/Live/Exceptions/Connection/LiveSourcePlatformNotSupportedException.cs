using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Connection;

/// <summary>The connector cannot run on the current operating system.</summary>
public sealed class LiveSourcePlatformNotSupportedException(string scheme) : System.NotSupportedException(
    LiveSourceMessages.Format(LiveSourceMessageKeys.PlatformNotSupported, scheme.ToUpperInvariant()))
{
}
