using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Networking;

/// <summary>Sends HTTP requests through the dispatcher shared by all plugins.</summary>
public interface IHttpClient
{
    /// <summary>
    /// Sends a request to an absolute HTTP(S) URL. The cancellation token covers pacing and receipt
    /// of response headers. Minimum request spacing is applied across plugins for the same origin.
    /// The caller owns both the request and response, and controls cancellation
    /// when reading the response body. HTTP error statuses are returned in the response.
    /// </summary>
    Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken,
        TimeSpan minimumRequestInterval = default);

    /// <summary>Fetches a text document and throws if the HTTP status is unsuccessful.</summary>
    async Task<string> GetStringAsync(Uri url, CancellationToken cancellationToken,
        TimeSpan minimumRequestInterval = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        using var response = await SendAsync(request, cancellationToken, minimumRequestInterval).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
    }
}
