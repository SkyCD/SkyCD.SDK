using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Connection;

/// <summary>No connector is registered for the requested URI scheme.</summary>
public sealed class LiveSourceSchemeNotSupportedException(string scheme)
    : System.NotSupportedException(
        LiveSourceMessages.Format(LiveSourceMessageKeys.SchemeNotSupported, scheme))
{
    /// <summary>The URI scheme that has no registered connector.</summary>
    public string Scheme { get; } = scheme;
}
