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
        public string Value { get; set; } = "stored";
    }

    [Fact]
    public async Task CapabilityCreatesIndependentPluginDefinedPages()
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
        Assert.False(first.IsChanged);

        firstDraft.Settings.Value = "edited";
        Assert.True(first.IsChanged);
        Assert.False(second.IsChanged);
        Assert.True((await first.ValidateAsync()).IsValid);
        Assert.Equal("stored", secondDraft.Settings.Value);
        Assert.Equal("stored", Assert.IsType<SampleConfiguration>(configuration).Settings.Value);

        await first.CommitAsync();
        Assert.Equal("edited", firstDraft.Persisted.Value);
        Assert.False(first.IsChanged);
    }

    [Fact]
    public async Task ValidationAndAbortDoNotPersistDraftChanges()
    {
        using var configuration = new SampleConfiguration();
        using var draft = Assert.IsType<SampleConfiguration>(await configuration.CreatePageAsync());
        draft.Settings.Value = "";

        var validation = await draft.ValidateAsync();
        Assert.False(validation.IsValid);
        Assert.Equal("A value is required.", validation.Error);
        Assert.Equal("stored", draft.Persisted.Value);
        Assert.True(draft.IsChanged);

        await draft.AbortAsync();
        Assert.Equal("stored", draft.Settings.Value);
        Assert.False(draft.IsChanged);
    }

    [Fact]
    public async Task NonGenericInterfaceForwardsCancellationToTypedCreation()
    {
        using IPluginConfigurationPage page = new SampleConfiguration();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => page.CreatePageAsync(cancellation.Token));
        await Assert.ThrowsAsync<OperationCanceledException>(() => page.ValidateAsync(cancellation.Token));
        await Assert.ThrowsAsync<OperationCanceledException>(() => page.CommitAsync(cancellation.Token));
    }

    [Fact]
    public async Task IsolatedPageMayUseDefaultAbort()
    {
        using IPluginConfigurationPage page = new IsolatedPage();
        await page.AbortAsync();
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
        private string savedValue = "stored";
        public string Title => "General";
        public SampleSettings Settings { get; } = new();
        public SampleSettings Persisted { get; } = new();
        public bool IsChanged => Settings.Value != savedValue;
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

        public Task<PluginConfigurationValidationResult> ValidateAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var valid = !string.IsNullOrWhiteSpace(Settings.Value);
            return Task.FromResult(new PluginConfigurationValidationResult
            {
                IsValid = valid,
                Error = valid ? null : "A value is required."
            });
        }

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Persisted.Value = Settings.Value;
            savedValue = Settings.Value;
            return Task.CompletedTask;
        }

        public Task AbortAsync(CancellationToken cancellationToken = default)
        {
            Settings.Value = savedValue;
            return Task.CompletedTask;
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

    private sealed class IsolatedPage : IPluginConfigurationPage<SampleSettings>
    {
        public string Title => "Isolated";
        public object Content { get; } = new();
        public bool IsChanged => false;
        public Task<IPluginConfigurationPage<SampleSettings>> CreatePageAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IPluginConfigurationPage<SampleSettings>>(new IsolatedPage());
        public Task<PluginConfigurationValidationResult> ValidateAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new PluginConfigurationValidationResult { IsValid = true });
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task OpenAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void Dispose() { }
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
