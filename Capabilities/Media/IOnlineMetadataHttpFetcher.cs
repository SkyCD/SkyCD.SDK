using System;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Fetches a text document for an online metadata lookup using the host's HTTP transport.</summary>
public interface IOnlineMetadataHttpFetcher
{
    /// <summary>
    /// Fetches an absolute HTTP(S) URL. The cancellation token covers any rate-limit wait and the request.
    /// Transport failures and unsuccessful HTTP responses are reported as exceptions.
    /// </summary>
    Task<string> GetStringAsync(Uri url, CancellationToken cancellationToken);
}
