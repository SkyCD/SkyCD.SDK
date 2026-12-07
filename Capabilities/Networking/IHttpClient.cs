using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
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

    /// <summary>Sends HEAD and returns the status and headers. The caller disposes the response.</summary>
    async Task<HttpResponseMessage> HeadAsync(Uri url, CancellationToken cancellationToken,
        TimeSpan minimumRequestInterval = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Head, url);
        return await SendAsync(request, cancellationToken, minimumRequestInterval).ConfigureAwait(false);
    }

    /// <summary>
    /// Streams a file as the raw POST body. The caller disposes the response.
    /// The content type defaults to application/octet-stream.
    /// </summary>
    Task<HttpResponseMessage> PostFileAsync(Uri url, string filePath, CancellationToken cancellationToken,
        string contentType = "application/octet-stream", TimeSpan minimumRequestInterval = default) =>
        SendFileAsync(HttpMethod.Post, url, filePath, contentType, cancellationToken, minimumRequestInterval);

    /// <summary>
    /// Streams a file as the raw PUT body. The caller disposes the response.
    /// The content type defaults to application/octet-stream.
    /// </summary>
    Task<HttpResponseMessage> PutFileAsync(Uri url, string filePath, CancellationToken cancellationToken,
        string contentType = "application/octet-stream", TimeSpan minimumRequestInterval = default) =>
        SendFileAsync(HttpMethod.Put, url, filePath, contentType, cancellationToken, minimumRequestInterval);

    /// <summary>
    /// Sends a readable stream as the raw POST body and disposes it when the send completes.
    /// The caller disposes the response. The content type defaults to application/octet-stream.
    /// </summary>
    Task<HttpResponseMessage> PostFileAsync(Uri url, Stream stream, CancellationToken cancellationToken,
        string contentType = "application/octet-stream", TimeSpan minimumRequestInterval = default) =>
        SendFileAsync(HttpMethod.Post, url, stream, contentType, cancellationToken, minimumRequestInterval);

    /// <summary>
    /// Sends a readable stream as the raw PUT body and disposes it when the send completes.
    /// The caller disposes the response. The content type defaults to application/octet-stream.
    /// </summary>
    Task<HttpResponseMessage> PutFileAsync(Uri url, Stream stream, CancellationToken cancellationToken,
        string contentType = "application/octet-stream", TimeSpan minimumRequestInterval = default) =>
        SendFileAsync(HttpMethod.Put, url, stream, contentType, cancellationToken, minimumRequestInterval);

    private async Task<HttpResponseMessage> SendFileAsync(HttpMethod method, Uri url, string filePath,
        string contentType, CancellationToken cancellationToken, TimeSpan minimumRequestInterval)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var stream = new FileStream(filePath, new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.Read,
            Options = FileOptions.Asynchronous | FileOptions.SequentialScan
        });
        return await SendFileAsync(method, url, stream, contentType, cancellationToken, minimumRequestInterval)
            .ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> SendFileAsync(HttpMethod method, Uri url, Stream stream,
        string contentType, CancellationToken cancellationToken, TimeSpan minimumRequestInterval)
    {
        using var request = new HttpRequestMessage { Content = new StreamContent(stream) };
        cancellationToken.ThrowIfCancellationRequested();
        request.Method = method;
        request.RequestUri = url;
        request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        return await SendAsync(request, cancellationToken, minimumRequestInterval).ConfigureAwait(false);
    }
}
