using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.DataLoss;
using SkyCD.SDK.FileFormats.Writing;
using SkyCD.SDK.Database.Catalog.Properties;
using Xunit;

namespace SkyCD.SDK.Tests.Database.Catalog;

public sealed class CatalogRepositoryWriterTests
{
    [Fact]
    public async Task DefaultAssessmentDoesNotReadTheCatalog()
    {
        var catalog = new Catalog();
        IFileWriterCapability writer = new TestWriter();
        Assert.Equal(0, (await writer.AssessDataLossAsync("catalog.test", catalog)).Count);
        Assert.Equal(1, await writer.WriteAsync("catalog.test", catalog));
    }

    [Fact]
    public async Task CatalogPropertiesReachWriterAssessment()
    {
        var catalog = new Catalog();
        IFileWriterCapability writer = new MetadataWriter();
        var loss = await writer.AssessDataLossAsync("catalog.test", catalog);
        var item = Assert.Single(loss.CategoryCounts);
        Assert.Equal(FileFormatDataLossCategories.CatalogMetadata, item.Key);
        Assert.Equal(1L, item.Value);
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



        public void Dispose()
        {
        }
    }

    private sealed class TestWriter : IFileWriterCapability
    {
        public FileFormatDescriptor SupportedFormat { get; } = new("test", "Test", [".test"], [], false, true);

        public async Task<long> WriteAsync(string destinationPath, ICatalog catalog,
            CancellationToken cancellationToken = default) =>
            await catalog.Items.GetAll(cancellationToken).LongCountAsync(cancellationToken);
    }

    private sealed class MetadataWriter : IFileWriterCapability
    {
        public FileFormatDescriptor SupportedFormat { get; } = new("test", "Test", [".test"], [], false, true);

        public Task<FileFormatDataLossCollection> AssessDataLossAsync(string fileName,
            ICatalog catalog, CancellationToken cancellationToken = default)
        {
            var loss = new FileFormatDataLossCollection();
            loss.Add(FileFormatDataLossCategories.CatalogMetadata, catalog.Properties.Count);
            return Task.FromResult(loss);
        }

        public Task<long> WriteAsync(string destinationPath, ICatalog catalog,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(0L);
    }
}
