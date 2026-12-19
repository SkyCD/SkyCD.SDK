using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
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
        Assert.Empty(await writer.AssessDataLossAsync("catalog.test", repository,
            new Dictionary<string, object?> { ["custom"] = 42 }));
        Assert.Equal(0, repository.Queries);
        Assert.Equal(1, await writer.WriteAsync("catalog.test", repository));
        Assert.Equal(1, repository.Queries);
    }

    [Fact]
    public async Task MetadataAssessmentReachesWriterAndDefaultsToLegacyAssessment()
    {
        var repository = new Repository();
        IFileWriter writer = new MetadataWriter();
        Assert.Empty(await writer.AssessDataLossAsync("catalog.test", repository));
        var item = Assert.Single(await writer.AssessDataLossAsync("catalog.test", repository,
            new Dictionary<string, object?> { ["custom"] = 42 }));
        Assert.Equal(FileFormatDataLossCategories.CatalogMetadata, item.Category);
        Assert.Equal("custom", item.Name);
        Assert.Equal(1, item.AffectedCount);
    }

    private sealed class Repository : ICatalogReadRepository
    {
        public int Queries { get; private set; }

        public IQueryable<CatalogRecord> QueryDocuments()
        {
            Queries++;
            return new[] { new CatalogRecord("item", "Item", CatalogRecordKind.File) }.AsQueryable();
        }
    }

    private sealed class TestWriter : IFileWriter
    {
        public FileFormatDescriptor SupportedFormat { get; } = new("test", "Test", [".test"], [], false, true);

        public async Task<long> WriteAsync(string destinationPath, ICatalogReadRepository catalog,
            IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default) =>
            await catalog.ReadDocumentsAsync(cancellationToken).LongCountAsync(cancellationToken);
    }

    private sealed class MetadataWriter : IFileWriter
    {
        public FileFormatDescriptor SupportedFormat { get; } = new("test", "Test", [".test"], [], false, true);

        public Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
            ICatalogReadRepository catalog, IReadOnlyDictionary<string, object?>? metadata,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<FileFormatDataLossItem> items = metadata is null
                ? []
                : metadata.Keys.Select(key => new FileFormatDataLossItem(
                    FileFormatDataLossCategories.CatalogMetadata, key, 1)).ToList();
            return Task.FromResult(items);
        }

        public Task<long> WriteAsync(string destinationPath, ICatalogReadRepository catalog,
            IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(0L);
    }
}
