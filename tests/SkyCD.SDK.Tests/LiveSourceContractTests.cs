using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Capabilities.Sources;
using Xunit;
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
                [LiveSourceRefreshSettings.AutomaticRefreshProperty] = "True"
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

    private sealed class TestToken : ICatalogMediaToken;

    private sealed class TestLiveSource : ILiveSource
    {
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
