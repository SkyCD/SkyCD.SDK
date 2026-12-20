using System;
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
    public void SourceIdentityIsStoredInProperties()
    {
        var record = new CatalogItem("original", "File", CatalogItemKind.File);
        var scoped = record.InSourceFolder("plugin", "folder");

        Assert.Equal("original", scoped.Properties.GetValue<string>(KnownPropertyKeys.LiveSourceRecordId));
        Assert.False(record.Properties.ContainsKey(KnownPropertyKeys.LiveSourceRecordId));
        Assert.Equal(scoped.Id, scoped.InSourceFolder("plugin", "folder").Id);
        Assert.Equal(CatalogItem.GetSourceItemId("plugin", "folder", "original"), scoped.Id);
        Assert.Equal("folder", scoped.ParentId);
    }

    [Fact]
    public async Task LiveSourceWithoutAFileImplementationDeclinesTheFile()
    {
        ILiveSource source = new TestLiveSource();
        var record = new CatalogItem("file", "File", CatalogItemKind.File);

        await Assert.ThrowsAsync<CatalogFileSourceNotSupportedException>(() =>
            source.OpenCatalogItemAsStreamAsync(record));
    }

    [Fact]
    public async Task OptedInInternetFolderRefreshesUsingTheRegisteredFolder()
    {
        var implementation = new TestLiveSource();
        ILiveSource source = implementation;
        var folder = new CatalogItem("folder", "Folder", CatalogItemKind.Folder);
        Assert.Empty(source.CreateBackgroundTasks(folder));

        folder = folder with
        {
            Properties = new PropertiesCollection
            {
                [KnownPropertyKeys.LiveSourceConfiguration] = new TestConfiguration { IsEnabled = true }
            }
        };
        var task = Assert.Single(source.CreateBackgroundTasks(folder));
        Assert.Equal(3600, task.RescheduleInterval);

        await task.RunAsync(CancellationToken.None);
        Assert.Empty(implementation.RefreshedFolders);
        await task.RunAsync(CancellationToken.None);
        Assert.Same(folder, Assert.Single(implementation.RefreshedFolders));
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
        }));
    }

    [Fact]
    public async Task ConfigurationAreaReturnsValidatedSettingsWithoutMutatingInitialModel()
    {
        ILiveSource source = new TestLiveSource(requiresEndpoint: true);
        var initial = new TestConfiguration { Endpoint = "https://initial.test/", IsEnabled = false };
        using var configuration = await source.CreateConfigurationAreaAsync("test", null, null, initial);
        var area = Assert.IsType<SourceConfigurationArea>(configuration);
        Assert.IsAssignableFrom<IConfigurationArea>(area);
        Assert.Equal("https://initial.test/", area.Endpoint);

        area.Endpoint = "";
        Assert.False(await area.ValidateAsync());
        Assert.Equal("https://initial.test/", initial.Endpoint);
        area.Endpoint = "https://edited.test/";
        Assert.True(await area.ValidateAsync());

        var accepted = Assert.IsType<TestConfiguration>(area.Configuration);
        Assert.Equal("https://edited.test/", accepted.Endpoint);
        Assert.False(accepted.IsEnabled);
        Assert.NotSame(initial, accepted);
        Assert.Equal("https://initial.test/", initial.Endpoint);
        area.Endpoint = "https://later.test/";
        Assert.Equal("https://edited.test/", accepted.Endpoint);
    }

    [Fact]
    public async Task DisposingSourceAreaDoesNotChangeInitialConfiguration()
    {
        ILiveSource source = new TestLiveSource(requiresEndpoint: true);
        var initial = new TestConfiguration { Endpoint = "https://initial.test/" };
        var configuration = await source.CreateConfigurationAreaAsync("test", null, null, initial);
        var area = Assert.IsType<SourceConfigurationArea>(configuration);
        area.Endpoint = "https://edited.test/";
        Assert.True(area.IsChanged);

        area.Dispose();

        Assert.Equal("https://initial.test/", initial.Endpoint);
        Assert.Throws<ObjectDisposedException>(() => area.Configuration);
    }

    [Fact]
    public async Task LiveSourceWithoutExtraFieldsProvidesDefaultConfigurationArea()
    {
        ILiveSource source = new TestLiveSource();
        using var area = await source.CreateConfigurationAreaAsync("test", null, null, null);
        Assert.False(area.IsChanged);
        Assert.True(await area.ValidateAsync());
        Assert.True(Assert.IsType<TestConfiguration>(area.Configuration).IsEnabled);
    }

    private sealed class SourceConfigurationArea(ILiveSourceConfigurationModel? initialConfiguration, bool requiresEndpoint) : ILiveSourceConfigurationArea
    {
        private bool disposed;
        private readonly string? initialEndpoint = (initialConfiguration as TestConfiguration)?.Endpoint;
        public string? Endpoint { get; set; } = (initialConfiguration as TestConfiguration)?.Endpoint;
        public object Content { get; } = new();
        public bool IsChanged => Endpoint != initialEndpoint;

        public Task<bool> ValidateAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(!requiresEndpoint || !string.IsNullOrWhiteSpace(Endpoint));

        public ILiveSourceConfigurationModel Configuration
        {
            get
            {
                ObjectDisposedException.ThrowIf(disposed, this);
                return new TestConfiguration
                {
                    Endpoint = Endpoint,
                    IsEnabled = initialConfiguration?.IsEnabled ?? true
                };
            }
        }

        public void Dispose() => disposed = true;
    }

    private sealed class TestConfiguration : ILiveSourceConfigurationModel
    {
        public bool IsEnabled { get; init; } = true;

        public string? Endpoint { get; init; }

        public bool InitialScanComplete { get; init; }
    }


    private sealed class TestLiveSource(bool requiresEndpoint = false) : ILiveSource
    {
        public System.Type ConfigurationModelType => typeof(TestConfiguration);
        public LiveSourceType Type => LiveSourceType.InternetSource;
        public IReadOnlyCollection<string> SupportedFolderTypes => [];

        public Task<ILiveSourceConfigurationArea> CreateConfigurationAreaAsync(string folderType, string? catalogPath,
            string? catalogParentId, ILiveSourceConfigurationModel? initialConfiguration,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<ILiveSourceConfigurationArea>(new SourceConfigurationArea(initialConfiguration, requiresEndpoint));

        public List<CatalogItem> RefreshedFolders { get; } = [];

        public Task RegisterAsync(CatalogItem folder, CancellationToken cancellationToken)
        {
            RefreshedFolders.Add(folder);
            return Task.CompletedTask;
        }

        public Task UnregisterAsync(string folderId, CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }
}
