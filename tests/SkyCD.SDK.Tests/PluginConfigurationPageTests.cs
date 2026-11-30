using SkyCD.SDK.Capabilities.Configuration;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class PluginConfigurationPageTests
{
    [Fact]
    public async Task AcceptUsesTheDraftWithoutCreatingTheView()
    {
        using var tokenSource = new CancellationTokenSource();
        var result = new PluginConfigurationResult { Success = true };
        using var page = new PluginConfigurationPage(
            () => throw new InvalidOperationException("Acceptance must not create the view."),
            token =>
            {
                Assert.Equal(tokenSource.Token, token);
                return Task.FromResult(result);
            });

        Assert.Same(result, await page.AcceptAsync(tokenSource.Token));
    }

    [Fact]
    public void ContentIsCreatedOnceAndDisposedOnce()
    {
        var creations = 0;
        var releases = 0;
        var content = new TrackingContent();
        using var page = new PluginConfigurationPage(
            () =>
            {
                creations++;
                return content;
            },
            _ => throw new InvalidOperationException("Disposal must not accept the draft."),
            () => releases++);

        Assert.Same(content, page.Content);
        Assert.Same(content, page.Content);
        page.Dispose();
        page.Dispose();

        Assert.Equal(1, creations);
        Assert.Equal(1, releases);
        Assert.Equal(1, content.DisposalCount);
        Assert.Throws<ObjectDisposedException>(() => page.Content);
    }

    [Fact]
    public async Task CanceledAcceptanceSkipsTheCallback()
    {
        using var page = new PluginConfigurationPage(
            () => new object(),
            _ => throw new InvalidOperationException("Canceled acceptance must not call the plugin."));

        await Assert.ThrowsAsync<OperationCanceledException>(() => page.AcceptAsync(new CancellationToken(true)));
    }

    private sealed class TrackingContent : IDisposable
    {
        public int DisposalCount { get; private set; }

        public void Dispose() => DisposalCount++;
    }
}
