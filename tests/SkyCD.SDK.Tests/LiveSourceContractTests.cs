using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Capabilities.Sources;
using Xunit;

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

    private sealed class TestLiveSource : ILiveSource
    {
        public LiveSourceType Type => LiveSourceType.InternetSource;
        public IReadOnlyCollection<string> SupportedFolderTypes => [];

        public Task<PluginConfigurationPage?> GetFormFieldsForCreateAsync(string folderType, string? catalogPath,
            string? catalogParentId, CancellationToken cancellationToken = default) =>
            Task.FromResult<PluginConfigurationPage?>(null);

        public Task RegisterAsync(CatalogRecord folder, ICatalogMediaToken token, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task UnregisterAsync(ICatalogMediaToken token, CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }
}
