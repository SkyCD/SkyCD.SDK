using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Models;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class PluginConfigurationPageTests
{
    private sealed class SampleSettings : IModel
    {
        public string Value { get; set; } = "default";
    }

    [Fact]
    public async Task AcceptUsesTheDraftWithoutCreatingTheView()
    {
        using var tokenSource = new CancellationTokenSource();
        var result = new PluginConfigurationResult<SampleSettings> { Success = true, Settings = new SampleSettings() };
        using var page = new PluginConfigurationPage<SampleSettings>(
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
        using var page = new PluginConfigurationPage<SampleSettings>(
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
        using var page = new PluginConfigurationPage<SampleSettings>(
            () => new object(),
            _ => throw new InvalidOperationException("Canceled acceptance must not call the plugin."));

        await Assert.ThrowsAsync<OperationCanceledException>(() => page.AcceptAsync(new CancellationToken(true)));
    }

    [Fact]
    public async Task FormPageReturnsTextFieldValues()
    {
        var result = new PluginFormResult
        {
            Success = true,
            Values = new System.Collections.Generic.Dictionary<string, string?> { ["endpoint"] = "https://example.test" }
        };
        using var page = new PluginFormPage(() => new object(), _ => Task.FromResult(result));

        var accepted = await page.AcceptAsync();

        Assert.True(accepted.Success);
        Assert.Equal("https://example.test", accepted.Values["endpoint"]);
    }

    private sealed class TrackingContent : IDisposable
    {
        public int DisposalCount { get; private set; }

        public void Dispose() => DisposalCount++;
    }
}
