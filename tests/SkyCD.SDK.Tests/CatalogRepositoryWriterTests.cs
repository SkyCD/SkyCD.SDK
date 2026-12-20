using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.SDK.Collections;
using SkyCD.SDK.Properties;
using SkyCD.SDK.Services;
using Xunit;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Tests;

public sealed class CatalogRepositoryWriterTests
{
    [Fact]
    public async Task DefaultAssessmentDoesNotReadTheCatalog()
    {
        var catalog = new Catalog();
        IFileWriter writer = new TestWriter();
        Assert.Empty(await writer.AssessDataLossAsync("catalog.test", catalog));
        Assert.Equal(1, await writer.WriteAsync("catalog.test", catalog));
    }

    [Fact]
    public async Task CatalogPropertiesReachWriterAssessment()
    {
        var catalog = new Catalog();
        IFileWriter writer = new MetadataWriter();
        var item = Assert.Single(await writer.AssessDataLossAsync("catalog.test", catalog));
        Assert.Equal(FileFormatDataLossCategories.CatalogMetadata, item.Category);
        Assert.Equal("custom", item.Name);
        Assert.Equal(1, item.AffectedCount);
    }

    [Fact]
    public async Task ItemsFindByIdQueriesTheCollection()
    {
        ICatalog catalog = new Catalog();
        Assert.Equal("item", catalog.Items.FindById("item")?.Id);
        Assert.Equal("item", catalog.Items.Where(record => record.Name == "Item").Single().Id);
        Assert.Equal("item", (await catalog.Items.FindByIdAsync("item"))?.Id);
        Assert.Null(await catalog.Items.FindByIdAsync("missing"));
    }

    private sealed class Catalog : ICatalog, ICatalogItemsCollection, IAsyncEnumerable<CatalogItem>
    {
        private readonly IQueryable<CatalogItem> query =
            new[] { new CatalogItem("item", "Item", CatalogItemKind.File) }.AsQueryable();

        public string Id => "catalog";
        public PropertiesCollection Properties { get; } = new() { ["custom"] = 42 };
        public ICatalogItemsCollection Items => this;
        public event EventHandler<CatalogItem>? Changed { add { } remove { } }
        bool System.Collections.Generic.ICollection<CatalogItem>.IsReadOnly => true;

        public Type ElementType => query.ElementType;
        public System.Linq.Expressions.Expression Expression => query.Expression;
        public IQueryProvider Provider => query.Provider;
        public IEnumerator<CatalogItem> GetEnumerator() => query.GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

        public async IAsyncEnumerator<CatalogItem> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            foreach (var record in query)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Yield();
                yield return record;
            }
        }

        public Task SaveAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task ReplaceAsync(IAsyncEnumerable<CatalogItem> documents,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task UpsertAsync(ICatalogMediaToken token, CatalogItem record,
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

        public async Task<long> WriteAsync(string destinationPath, ICatalog catalog,
            CancellationToken cancellationToken = default) =>
            await catalog.Items.GetAll(cancellationToken).LongCountAsync(cancellationToken);
    }

    private sealed class MetadataWriter : IFileWriter
    {
        public FileFormatDescriptor SupportedFormat { get; } = new("test", "Test", [".test"], [], false, true);

        public Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
            ICatalog catalog, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<FileFormatDataLossItem> items = catalog.Properties.Keys.Select(key =>
                new FileFormatDataLossItem(FileFormatDataLossCategories.CatalogMetadata, key, 1)).ToList();
            return Task.FromResult(items);
        }

        public Task<long> WriteAsync(string destinationPath, ICatalog catalog,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(0L);
    }
}
