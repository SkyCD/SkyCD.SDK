using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.SDK.Properties;
using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogRepositoryWriterTests
{
    [Fact]
    public async Task DefaultAssessmentDoesNotReadTheRepository()
    {
        var repository = new Repository();
        IFileWriter writer = new TestWriter();
        Assert.Empty(await writer.AssessDataLossAsync("catalog.test", repository));
        Assert.Equal(0, repository.Queries);
        Assert.Equal(1, await writer.WriteAsync("catalog.test", repository));
        Assert.Equal(1, repository.Queries);
    }

    [Fact]
    public async Task CatalogPropertiesReachWriterAssessment()
    {
        var repository = new Repository();
        IFileWriter writer = new MetadataWriter();
        var item = Assert.Single(await writer.AssessDataLossAsync("catalog.test", repository));
        Assert.Equal(FileFormatDataLossCategories.CatalogMetadata, item.Category);
        Assert.Equal("custom", item.Name);
        Assert.Equal(1, item.AffectedCount);
    }

    private sealed class Repository : ICatalogRepository, ICatalogItemRepository
    {
        public int Queries { get; private set; }
        public string Id => "catalog";
        public PropertiesCollection Properties { get; } = new() { ["custom"] = 42 };
        public ICatalogItemRepository Items => this;

        public IQueryable<CatalogRecord> QueryDocuments()
        {
            Queries++;
            return new[] { new CatalogRecord("item", "Item", CatalogRecordKind.File) }.AsQueryable();
        }

        public Task SavePropertiesAsync(PropertiesCollection properties,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task ReplaceDocumentsAsync(IAsyncEnumerable<CatalogRecord> documents,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task UpsertAsync(ICatalogMediaToken token, CatalogRecord record,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task DeleteAsync(ICatalogMediaToken token, string sourceRecordId,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public void Dispose()
        {
        }
    }

    private sealed class TestWriter : IFileWriter
    {
        public FileFormatDescriptor SupportedFormat { get; } = new("test", "Test", [".test"], [], false, true);

        public async Task<long> WriteAsync(string destinationPath, ICatalogRepository catalog,
            CancellationToken cancellationToken = default) =>
            await catalog.Items.ReadDocumentsAsync(cancellationToken).LongCountAsync(cancellationToken);
    }

    private sealed class MetadataWriter : IFileWriter
    {
        public FileFormatDescriptor SupportedFormat { get; } = new("test", "Test", [".test"], [], false, true);

        public Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
            ICatalogRepository catalog, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<FileFormatDataLossItem> items = catalog.Properties.Keys.Select(key =>
                new FileFormatDataLossItem(FileFormatDataLossCategories.CatalogMetadata, key, 1)).ToList();
            return Task.FromResult(items);
        }

        public Task<long> WriteAsync(string destinationPath, ICatalogRepository catalog,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(0L);
    }
}
