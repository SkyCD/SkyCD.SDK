using System.Net;
using System.Net.Http;
using SkyCD.SDK.Networking;
using Xunit;

namespace SkyCD.SDK.Tests.Networking;

public sealed class PluginHttpClientTests
{
    private static readonly Uri Url = new("https://example.org/file");

    [Fact]
    public async Task HeadUsesTheDispatcherAndReturnsStatusAndHeaders()
    {
        IHttpClientService client = new TestClient((request, interval, _) =>
        {
            Assert.Equal(HttpMethod.Head, request.Method);
            Assert.Equal(Url, request.RequestUri);
            Assert.Null(request.Content);
            Assert.Equal(TimeSpan.FromSeconds(1), interval);
            var response = new HttpResponseMessage(HttpStatusCode.NotFound);
            response.Headers.TryAddWithoutValidation("ETag", "\"example\"");
            return Task.FromResult(response);
        });

        using var response = await client.HeadAsync(Url, CancellationToken.None, TimeSpan.FromSeconds(1));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("\"example\"", response.Headers.ETag?.Tag);
    }

    [Theory]
    [InlineData(true, "application/octet-stream")]
    [InlineData(false, "image/png")]
    public async Task UploadStreamsFileWithTheRequestedMethod(bool post, string contentType)
    {
        var path = Path.GetTempFileName();
        try
        {
            byte[] expected = [0, 1, 255];
            await File.WriteAllBytesAsync(path, expected);
            using var cancellation = new CancellationTokenSource();
            var token = cancellation.Token;
            var interval = TimeSpan.FromSeconds(2);
            IHttpClientService client = new TestClient(async (request, spacing, requestToken) =>
            {
                Assert.Equal(post ? HttpMethod.Post : HttpMethod.Put, request.Method);
                Assert.Equal(Url, request.RequestUri);
                Assert.Equal(interval, spacing);
                Assert.Equal(token, requestToken);
                var content = Assert.IsType<StreamContent>(request.Content);
                Assert.Equal(contentType, content.Headers.ContentType?.MediaType);
                Assert.Equal(expected, await content.ReadAsByteArrayAsync(requestToken));
                return new HttpResponseMessage(HttpStatusCode.Created);
            });

            using var response = post
                ? await client.PostFileAsync(Url, path, token, minimumRequestInterval: interval)
                : await client.PutFileAsync(Url, path, token, contentType, interval);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            using var releasedFile = File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        }
        finally
        {
            File.Delete(path);
        }
    }


    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UploadAcceptsAMemoryStream(bool post)
    {
        byte[] expected = [0, 1, 255];
        var stream = new MemoryStream(expected);
        IHttpClientService client = new TestClient(async (request, _, token) =>
        {
            Assert.Equal(post ? HttpMethod.Post : HttpMethod.Put, request.Method);
            var content = Assert.IsType<StreamContent>(request.Content);
            Assert.Equal(expected, await content.ReadAsByteArrayAsync(token));
            return new HttpResponseMessage(HttpStatusCode.Created);
        });

        using var response = post
            ? await client.PostFileAsync(Url, stream, CancellationToken.None)
            : await client.PutFileAsync(Url, stream, CancellationToken.None);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(stream.CanRead);
    }

    private sealed class TestClient(
        Func<HttpRequestMessage, TimeSpan, CancellationToken, Task<HttpResponseMessage>> send) : IHttpClientService
    {
        public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken,
            TimeSpan minimumRequestInterval = default) => send(request, minimumRequestInterval, cancellationToken);
    }
}
