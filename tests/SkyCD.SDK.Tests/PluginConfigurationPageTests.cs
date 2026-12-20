using System;
using System.Collections.Generic;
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
    public async Task CapabilityCreatesPluginDefinedPagesThroughTheNonGenericContract()
    {
        IPluginConfigurationCapability capability = new SampleCapability();
        using var configuration = capability.ConfigurationPages["general"];
        Assert.Equal("General", configuration.Title);
        Assert.Equal(typeof(SampleSettings), configuration.SettingsType);

        using var first = await configuration.CreatePageAsync();
        using var second = await configuration.CreatePageAsync();
        var firstDraft = Assert.IsType<SampleConfiguration>(first);
        var secondDraft = Assert.IsType<SampleConfiguration>(second);
        Assert.NotSame(firstDraft, secondDraft);
        Assert.NotSame(configuration, firstDraft);
        Assert.NotSame(firstDraft.Content, secondDraft.Content);

        firstDraft.Settings.Value = "edited";
        var result = await first.AcceptAsync();
        Assert.True(result.Success);
        Assert.Equal("edited", Assert.IsType<SampleSettings>(result.SettingsModel).Value);
        Assert.Equal("stored", secondDraft.Settings.Value);
        Assert.Equal("stored", Assert.IsType<SampleConfiguration>(configuration).Settings.Value);
    }

    [Fact]
    public async Task NonGenericInterfaceForwardsCancellationToTypedMethods()
    {
        using IPluginConfigurationPage page = new SampleConfiguration();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => page.CreatePageAsync(cancellation.Token));
        await Assert.ThrowsAsync<OperationCanceledException>(() => page.AcceptAsync(cancellation.Token));
    }

    [Fact]
    public async Task TypedPageExposesItsTypedDraftAndResult()
    {
        using IPluginConfigurationPage<SampleSettings> configuration = new SampleConfiguration();
        using var page = await configuration.CreatePageAsync();
        PluginConfigurationResult<SampleSettings> result = await page.AcceptAsync();

        Assert.Equal("stored", result.Settings?.Value);
    }

    [Fact]
    public async Task ConfigurationPageExposesNavigationThroughTheSameContract()
    {
        using var sample = new SampleConfiguration();
        IPluginConfigurationPage page = sample;
        using var cancellation = new CancellationTokenSource();

        await page.OpenAsync(cancellation.Token);

        Assert.Equal(cancellation.Token, sample.OpenedWith);
    }

    private sealed class SampleCapability : IPluginConfigurationCapability
    {
        public IReadOnlyDictionary<string, IPluginConfigurationPage> ConfigurationPages { get; } =
            new Dictionary<string, IPluginConfigurationPage> { ["general"] = new SampleConfiguration() };
    }

    private sealed class SampleConfiguration : IPluginConfigurationPage<SampleSettings>
    {
        private bool disposed;
        private object? content;
        public string Title => "General";
        public SampleSettings Settings { get; } = new() { Value = "stored" };
        public CancellationToken? OpenedWith { get; private set; }

        public object Content
        {
            get
            {
                ObjectDisposedException.ThrowIf(disposed, this);
                return content ??= new object();
            }
        }

        public Task<IPluginConfigurationPage<SampleSettings>> CreatePageAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<IPluginConfigurationPage<SampleSettings>>(new SampleConfiguration());
        }

        public Task<PluginConfigurationResult<SampleSettings>> AcceptAsync(CancellationToken cancellationToken = default)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new PluginConfigurationResult<SampleSettings>
            {
                Success = true,
                Settings = new SampleSettings { Value = Settings.Value }
            });
        }

        public Task OpenAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            OpenedWith = cancellationToken;
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            disposed = true;
            content = null;
        }
    }

    [Fact]
    public async Task FormPageReturnsTextFieldValues()
    {
        var result = new PluginFormResult
        {
            Success = true,
            Values = new Dictionary<string, string?> { ["endpoint"] = "https://example.test" }
        };
        using var page = new PluginFormPage(() => new object(), _ => Task.FromResult(result));

        var accepted = await page.AcceptAsync();

        Assert.True(accepted.Success);
        Assert.Equal("https://example.test", accepted.Values["endpoint"]);
    }
}
