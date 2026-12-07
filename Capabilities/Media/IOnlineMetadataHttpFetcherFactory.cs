using System;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Creates HTTP fetchers scoped to one plugin.</summary>
public interface IOnlineMetadataHttpFetcherFactory
{
    /// <summary>
    /// Creates a reusable fetcher. A nonnegative minimum interval specifies how far apart its requests
    /// must start. Fetchers created by this factory share request timing, including across requests
    /// made through different fetchers. Use <see cref="TimeSpan.Zero"/> for no additional delay.
    /// </summary>
    IOnlineMetadataHttpFetcher Create(TimeSpan minimumRequestInterval);
}
