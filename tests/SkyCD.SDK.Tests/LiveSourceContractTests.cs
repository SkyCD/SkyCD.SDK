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

namespace SkyCD.SDK.Tests;

public sealed class LiveSourceContractTests
{
    [Fact]
    public async Task LiveSourceWithoutAFileImplementationDeclinesTheFile()
    {
        ILiveSource source = new TestLiveSource();
        var record = new CatalogRecord("file", "File", CatalogRecordKind.File);

        await Assert.ThrowsAsync<CatalogFileSourceNotSupportedException>(() =>
            source.OpenCatalogItemAsStreamAsync(record));
    }

    [Fact]
    public async Task OptedInInternetFolderRefreshesUsingTheExistingToken()
    {
        var implementation = new TestLiveSource();
        ILiveSource source = implementation;
        var folder = new CatalogRecord("folder", "Folder", CatalogRecordKind.Folder);
        Assert.Empty(source.CreateBackgroundTasks(folder, new TestToken()));

        folder = folder with
        {
            Properties = new Dictionary<string, object?>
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
        var folder = new CatalogRecord("folder", "Folder", CatalogRecordKind.Folder)
        {
            Properties = new Dictionary<string, object?>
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
            Properties = new Dictionary<string, object?> { [KnownPropertyKeys.LiveSourceConfiguration] = configuration }
        }, new TestToken()));
    }

    private sealed class TestConfiguration : ILiveSourceConfigurationModel
    {
        public bool IsEnabled { get; init; } = true;

        public string? Endpoint { get; init; }

        public bool InitialScanComplete { get; init; }
    }

    private sealed class TestToken : ICatalogMediaToken;

    private sealed class TestLiveSource : ILiveSource
    {
        public System.Type ConfigurationModelType => typeof(TestConfiguration);
        public LiveSourceType Type => LiveSourceType.InternetSource;
        public IReadOnlyCollection<string> SupportedFolderTypes => [];

        public Task<PluginConfigurationPage?> GetFormFieldsForCreateAsync(string folderType, string? catalogPath,
            string? catalogParentId, CancellationToken cancellationToken = default) =>
            Task.FromResult<PluginConfigurationPage?>(null);

        public List<ICatalogMediaToken> RefreshTokens { get; } = [];

        public Task RegisterAsync(CatalogRecord folder, ICatalogMediaToken token, CancellationToken cancellationToken)
        {
            RefreshTokens.Add(token);
            return Task.CompletedTask;
        }

        public Task UnregisterAsync(ICatalogMediaToken token, CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }
}
