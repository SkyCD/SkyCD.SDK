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
        var configuration = capability.ConfigurationPages["general"];
        Assert.Equal("General", configuration.Title);

        using var first = await configuration.CreatePageAsync();
        using var second = await configuration.CreatePageAsync();
        var firstInstance = Assert.IsType<SampleInstance>(first);
        var secondInstance = Assert.IsType<SampleInstance>(second);
        Assert.NotSame(firstInstance, secondInstance);
        Assert.NotSame(configuration, firstInstance);
        Assert.NotSame(firstInstance.Content, secondInstance.Content);
        Assert.False(first.IsChanged);

        firstInstance.Settings.Value = "edited";
        Assert.True(first.IsChanged);
        Assert.False(second.IsChanged);
        Assert.True(await first.ValidateAsync());
        Assert.Equal("stored", secondInstance.Settings.Value);
        Assert.Equal("stored", Assert.IsType<SampleConfiguration>(configuration).Persisted.Value);

        await first.CommitAsync();
        Assert.Equal("edited", firstInstance.Persisted.Value);
        Assert.False(first.IsChanged);
        using var reopened = Assert.IsType<SampleInstance>(await configuration.CreatePageAsync());
        Assert.Equal("edited", reopened.Settings.Value);
        Assert.False(reopened.IsChanged);
    }

    [Fact]
    public async Task CapabilityCanExposePagesWithIndependentSettingsImplementations()
    {
        IPluginConfigurationCapability capability = new SampleCapability();
        using var general = await capability.ConfigurationPages["general"].CreatePageAsync();
        using var other = await capability.ConfigurationPages["other"].CreatePageAsync();

        Assert.IsType<SampleInstance>(general);
        Assert.IsType<IsolatedInstance>(other);
        Assert.True(await other.ValidateAsync());
    }

    [Fact]
    public async Task ValidationAndAbortDoNotPersistInstanceChanges()
    {
        var configuration = new SampleConfiguration();
        using var instance = Assert.IsType<SampleInstance>(await configuration.CreatePageAsync());
        instance.Settings.Value = "";

        var validation = await instance.ValidateAsync();
        Assert.False(validation);
        Assert.Equal("A value is required.", instance.ValidationError);
        Assert.Equal("stored", instance.Persisted.Value);
        Assert.True(instance.IsChanged);

        instance.Settings.Value = "corrected";
        Assert.True(await instance.ValidateAsync());
        Assert.Null(instance.ValidationError);
        Assert.Equal("stored", instance.Persisted.Value);
        await instance.AbortAsync();
        Assert.Equal("stored", instance.Settings.Value);
        Assert.False(instance.IsChanged);
    }

    [Fact]
    public async Task DisposingChangedInstanceAbortsUncommittedChanges()
    {
        var configuration = new SampleConfiguration();
        var instance = await configuration.CreatePageAsync();
        var sample = Assert.IsType<SampleInstance>(instance);
        sample.Settings.Value = "edited";
        instance.Dispose();

        Assert.False(instance.IsChanged);
        Assert.Equal(1, sample.AbortCount);
        Assert.Equal("stored", sample.Settings.Value);
        Assert.Equal("stored", configuration.Persisted.Value);
    }

    [Fact]
    public async Task DisposingUnchangedOrCommittedInstanceSkipsAbort()
    {
        var configuration = new SampleConfiguration();
        var unchanged = await configuration.CreatePageAsync();
        unchanged.Dispose();
        Assert.Equal(0, Assert.IsType<SampleInstance>(unchanged).AbortCount);

        var instance = await configuration.CreatePageAsync();
        var sample = Assert.IsType<SampleInstance>(instance);
        sample.Settings.Value = "edited";
        await instance.CommitAsync();
        instance.Dispose();

        Assert.Equal(0, sample.AbortCount);
        Assert.Equal("edited", configuration.Persisted.Value);
    }

    [Fact]
    public async Task PageAndInstanceSupportCancellation()
    {
        IPluginConfigurationPage page = new SampleConfiguration();
        using var instance = await page.CreatePageAsync();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => page.CreatePageAsync(cancellation.Token));
        await Assert.ThrowsAsync<OperationCanceledException>(() => instance.ValidateAsync(cancellation.Token));
        await Assert.ThrowsAsync<OperationCanceledException>(() => instance.CommitAsync(cancellation.Token));
    }

    [Fact]
    public async Task IsolatedInstanceMayUseDefaultAbort()
    {
        using IPluginConfigurationPageInstance instance = new IsolatedInstance();
        await instance.AbortAsync();
    }

    [Fact]
    public async Task ConfigurationPageExposesNavigationThroughTheSameContract()
    {
        var sample = new SampleConfiguration();
        IPluginConfigurationPage page = sample;
        using var cancellation = new CancellationTokenSource();

        await page.OpenAsync(cancellation.Token);

        Assert.Equal(cancellation.Token, sample.OpenedWith);
    }

    private sealed class SampleCapability : IPluginConfigurationCapability
    {
        public IReadOnlyDictionary<string, IPluginConfigurationPage> ConfigurationPages { get; } =
            new Dictionary<string, IPluginConfigurationPage>
            {
                ["general"] = new SampleConfiguration(),
                ["other"] = new IsolatedConfiguration()
            };
    }

    private sealed class SampleConfiguration : IPluginConfigurationPage
    {
        public string Title => "General";
        public SampleSettings Persisted { get; } = new();
        public CancellationToken? OpenedWith { get; private set; }

        public Task<IPluginConfigurationPageInstance> CreatePageAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<IPluginConfigurationPageInstance>(new SampleInstance(Persisted));
        }

        public Task OpenAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            OpenedWith = cancellationToken;
            return Task.CompletedTask;
        }
    }

    private sealed class SampleInstance(SampleSettings persisted) : IPluginConfigurationPageInstance
    {
        private object? content;
        private string savedValue = persisted.Value;
        public SampleSettings Settings { get; } = new() { Value = persisted.Value };
        public SampleSettings Persisted => persisted;
        public bool IsChanged => Settings.Value != savedValue;
        public int AbortCount { get; private set; }
        public string? ValidationError { get; private set; }
        public object Content => content ??= new object();

        public Task<bool> ValidateAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var valid = !string.IsNullOrWhiteSpace(Settings.Value);
            ValidationError = valid ? null : "A value is required.";
            return Task.FromResult(valid);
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
            AbortCount++;
            Settings.Value = savedValue;
            return Task.CompletedTask;
        }
    }

    private sealed class IsolatedConfiguration : IPluginConfigurationPage
    {
        public string Title => "Other";
        public Task<IPluginConfigurationPageInstance> CreatePageAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IPluginConfigurationPageInstance>(new IsolatedInstance());
        public Task OpenAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class IsolatedInstance : IPluginConfigurationPageInstance
    {
        public object Content { get; } = new();
        public bool IsChanged => false;
        public Task<bool> ValidateAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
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
