using System.Collections.Generic;
using System.Threading;
using System.Text.Json;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Capabilities.Sources;
using Xunit;
using SkyCD.SDK.Properties;
using SkyCD.SDK.Capabilities.Sources.Exceptions;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Tests;

public sealed class LiveSourceContractTests
{
    [Fact]
    public async Task LiveSourceWithoutAFileImplementationDeclinesTheFile()
    {
        ILiveSource source = new TestLiveSource();
        var record = new CatalogItem("file", "File", CatalogItemKind.File);

        await Assert.ThrowsAsync<CatalogFileSourceNotSupportedException>(() =>
            source.OpenCatalogItemAsStreamAsync(record));
    }

    [Fact]
    public async Task OptedInInternetFolderRefreshesUsingTheExistingToken()
    {
        var implementation = new TestLiveSource();
        ILiveSource source = implementation;
        var folder = new CatalogItem("folder", "Folder", CatalogItemKind.Folder);
        Assert.Empty(source.CreateBackgroundTasks(folder, new TestToken()));

        folder = folder with
        {
            Properties = new PropertiesCollection
            {
                [KnownPropertyKeys.LiveSourceConfiguration] = new TestConfiguration { IsEnabled = true }
            }
        };
        var token = new TestToken();
        var task = Assert.Single(source.CreateBackgroundTasks(folder, token));
        Assert.Equal(3600, task.RescheduleInterval);

        await task.RunAsync(CancellationToken.None);
        Assert.Empty(implementation.RefreshTokens);
        await task.RunAsync(CancellationToken.None);
        Assert.Same(token, Assert.Single(implementation.RefreshTokens));
    }

    [Fact]
    public void StoredConfigurationParsesIntoTheDeclaredModel()
    {
        ILiveSource source = new TestLiveSource();
        var folder = new CatalogItem("folder", "Folder", CatalogItemKind.Folder)
        {
            Properties = new PropertiesCollection
            {
                [KnownPropertyKeys.LiveSourceConfiguration] = JsonSerializer.SerializeToElement(new Dictionary<string, object?>
                {
                    ["isEnabled"] = false,
                    ["endpoint"] = "https://example.test/",
                    ["initialScanComplete"] = true
                })
            }
        };

        var configuration = Assert.IsType<TestConfiguration>(folder.Properties.GetValue<JsonElement>(KnownPropertyKeys.LiveSourceConfiguration).Deserialize(source.ConfigurationModelType, JsonSerializerOptions.Web));
        Assert.Equal("https://example.test/", configuration.Endpoint);
        Assert.True(configuration.InitialScanComplete);
        Assert.False(configuration.IsEnabled);
        var serialized = JsonSerializer.SerializeToElement(configuration, JsonSerializerOptions.Web);
        Assert.False(serialized.GetProperty("isEnabled").GetBoolean());
        Assert.Equal("https://example.test/", serialized.GetProperty("endpoint").GetString());
        Assert.True(serialized.GetProperty("initialScanComplete").GetBoolean());
        Assert.False(serialized.TryGetProperty(nameof(TestConfiguration.IsEnabled), out _));
        Assert.Empty(source.CreateBackgroundTasks(folder with
        {
            Properties = new PropertiesCollection { [KnownPropertyKeys.LiveSourceConfiguration] = configuration }
        }, new TestToken()));
    }

    [Fact]
    public async Task ConfigurationAreaSubmitsTypedSettingsOnlyOnCommit()
    {
        ILiveSource source = new TestLiveSource(hasArea: true);
        var initial = new TestConfiguration { Endpoint = "https://initial.test/", IsEnabled = false };
        var context = new TestConfigurationContext { Configuration = initial };
        using var configuration = await source.CreateConfigurationAreaAsync(context);
        var area = Assert.IsType<SourceConfigurationArea>(configuration);
        Assert.Equal("https://initial.test/", area.Endpoint);

        area.Endpoint = "";
        Assert.False(await area.ValidateAsync());
        Assert.Same(initial, context.Configuration);
        area.Endpoint = "https://edited.test/";
        Assert.True(await area.ValidateAsync());
        Assert.Same(initial, context.Configuration);

        await area.CommitAsync();
        var committed = Assert.IsType<TestConfiguration>(context.Configuration);
        Assert.Equal("https://edited.test/", committed.Endpoint);
        Assert.False(committed.IsEnabled);
        Assert.False(area.IsChanged);
    }

    [Fact]
    public async Task DisposingUncommittedSourceAreaDoesNotSubmitConfiguration()
    {
        ILiveSource source = new TestLiveSource(hasArea: true);
        var context = new TestConfigurationContext();
        var configuration = await source.CreateConfigurationAreaAsync(context);
        var area = Assert.IsType<SourceConfigurationArea>(configuration);
        area.Endpoint = "https://edited.test/";
        Assert.True(area.IsChanged);

        configuration!.Dispose();

        Assert.False(area.IsChanged);
        Assert.Null(context.Configuration);
    }

    [Fact]
    public async Task LiveSourceWithoutExtraFieldsCanOmitConfigurationArea()
    {
        ILiveSource source = new TestLiveSource();
        Assert.Null(await source.CreateConfigurationAreaAsync(new TestConfigurationContext()));
    }

    private sealed class TestConfigurationContext : ILiveSourceConfigurationContext
    {
        public string FolderType => "test";
        public string? CatalogPath => null;
        public string? CatalogParentId => null;
        public ILiveSourceConfigurationModel? Configuration { get; set; }
    }

    private sealed class SourceConfigurationArea(ILiveSourceConfigurationContext context) : IConfigurationArea
    {
        private string? savedEndpoint = (context.Configuration as TestConfiguration)?.Endpoint;
        public string? Endpoint { get; set; } = (context.Configuration as TestConfiguration)?.Endpoint;
        public object Content { get; } = new();
        public bool IsChanged => Endpoint != savedEndpoint;

        public Task<bool> ValidateAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(!string.IsNullOrWhiteSpace(Endpoint));

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            context.Configuration = new TestConfiguration
            {
                Endpoint = Endpoint,
                IsEnabled = context.Configuration?.IsEnabled ?? true
            };
            savedEndpoint = Endpoint;
            return Task.CompletedTask;
        }

        public Task AbortAsync(CancellationToken cancellationToken = default)
        {
            Endpoint = savedEndpoint;
            return Task.CompletedTask;
        }
    }

    private sealed class TestConfiguration : ILiveSourceConfigurationModel
    {
        public bool IsEnabled { get; init; } = true;

        public string? Endpoint { get; init; }

        public bool InitialScanComplete { get; init; }
    }

    private sealed class TestToken : ICatalogMediaToken;

    private sealed class TestLiveSource(bool hasArea = false) : ILiveSource
    {
        public System.Type ConfigurationModelType => typeof(TestConfiguration);
        public LiveSourceType Type => LiveSourceType.InternetSource;
        public IReadOnlyCollection<string> SupportedFolderTypes => [];

        public Task<IConfigurationArea?> CreateConfigurationAreaAsync(ILiveSourceConfigurationContext context,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IConfigurationArea?>(hasArea ? new SourceConfigurationArea(context) : null);

        public List<ICatalogMediaToken> RefreshTokens { get; } = [];

        public Task RegisterAsync(CatalogItem folder, ICatalogMediaToken token, CancellationToken cancellationToken)
        {
            RefreshTokens.Add(token);
            return Task.CompletedTask;
        }

        public Task UnregisterAsync(ICatalogMediaToken token, CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }
}
