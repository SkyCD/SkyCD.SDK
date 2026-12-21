using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Catalog.Items;
using SkyCD.SDK.Properties;
using SkyCD.SDK.Sources.Exceptions;
using SkyCD.SDK.Sources.Live;
using SkyCD.SDK.Sources.Live.Configuration;
using SkyCD.SDK.Sources.Live.Sessions;
using SkyCD.SDK.UI.Configuration;
using Xunit;

namespace SkyCD.SDK.Tests.Sources.Live;

public sealed class LiveSourceContractTests
{
    [Fact]
    public void SourceIdentityIsStoredInProperties()
    {
        var record = new CatalogItem("plugin-defined-id", "File", CatalogItemKind.File)
        {
            ParentId = "folder",
            Properties = new PropertiesCollection { [KnownPropertyKeys.LiveSourceRecordId] = "original" }
        };

        Assert.Equal("original", record.Properties.GetValue<string>(KnownPropertyKeys.LiveSourceRecordId));
        Assert.Equal("plugin-defined-id", record.Id);
        Assert.Equal("folder", record.ParentId);
    }

    [Fact]
    public async Task LiveSourceWithoutAFileImplementationDeclinesTheFile()
    {
        ILiveSourceCapability source = new TestLiveSource();
        var record = new CatalogItem("file", "File", CatalogItemKind.File);

        await Assert.ThrowsAsync<CatalogFileSourceNotSupportedException>(() =>
            source.OpenCatalogItemAsStreamAsync(record));
    }

    [Fact]
    public async Task OptedInInternetFolderRefreshesUsingTheRegisteredFolder()
    {
        var implementation = new TestLiveSource();
        ILiveSourceCapability source = implementation;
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
        ILiveSourceCapability source = new TestLiveSource();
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
        ILiveSourceCapability source = new TestLiveSource(requiresEndpoint: true);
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
        ILiveSourceCapability source = new TestLiveSource(requiresEndpoint: true);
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
        ILiveSourceCapability source = new TestLiveSource();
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


    [Fact]
    public async Task FileTransferIsASeparateLiveSourceCapability()
    {
        ILiveSourceCapability source = new TestFileTransferSource();
        var transfer = Assert.IsAssignableFrom<ILiveSourceFileTransferCapability>(source);
        Assert.IsNotAssignableFrom<ILiveSourceSession>(source);
        Assert.IsNotAssignableFrom<ILiveSourceFileTransferCapability>(new TestLiveSource());

        using var output = new MemoryStream();
        await transfer.CopyFileToAsync("/folder/file", output, CancellationToken.None);
        Assert.Equal(new byte[] { 1, 2, 3 }, output.ToArray());
    }

    private sealed class TestFileTransferSource : TestLiveSource, ILiveSourceFileTransferCapability
    {
        public Task CopyFileToAsync(string path, Stream destination, CancellationToken cancellationToken) =>
            destination.WriteAsync(new byte[] { 1, 2, 3 }, cancellationToken).AsTask();
    }

    private class TestLiveSource(bool requiresEndpoint = false) : ILiveSourceCapability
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
