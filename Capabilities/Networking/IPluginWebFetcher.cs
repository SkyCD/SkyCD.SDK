using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Networking;

/// <summary>Sends HTTP requests using the host's transport.</summary>
public interface IPluginWebFetcher
{
    /// <summary>
    /// Sends a request to an absolute HTTP(S) URL. The cancellation token covers pacing and receipt
    /// of response headers. The caller owns both the request and response, and controls cancellation
    /// when reading the response body. HTTP error statuses are returned in the response.
    /// </summary>
    Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken);

    /// <summary>Fetches a text document and throws if the HTTP status is unsuccessful.</summary>
    async Task<string> GetStringAsync(Uri url, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        using var response = await SendAsync(request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
    }
}
