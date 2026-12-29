using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Database.Catalog.Properties;
using Xunit;

namespace SkyCD.SDK.Tests.Database.Catalog;

public sealed class CatalogCollectionTests
{
    [Fact]
    public async Task CollectionExposesCatalogsByIdAndActiveCatalog()
    {
        var active = new TestCatalog("active");
        var named = new TestCatalog("5241545");
        ICatalogCollection catalogs = new TestCatalogCollection(active, named);

        Assert.Same(active, catalogs.Active);
        Assert.Same(named, catalogs["5241545"]);
        Assert.Same(named, catalogs.FindById("5241545"));
        Assert.Same(named, await catalogs.FindByIdAsync("5241545"));
        Assert.Null(catalogs.FindById("missing"));
        Assert.Equal(["active", "5241545"], catalogs.Select(catalog => catalog.Id));
        Assert.Equal(["active", "5241545"], (await catalogs.GetAll().ToArrayAsync()).Select(catalog => catalog.Id));
    }

    [Fact]
    public void CatalogCollectionIsReadOnly()
    {
        var catalog = new TestCatalog("active");
        ICatalogCollection catalogs = new TestCatalogCollection(catalog);
        ICollection<ICatalog> collection = catalogs;

        Assert.True(collection.IsReadOnly);
        Assert.Single(collection);
        Assert.True(collection.Contains(new TestCatalog("active")));
        Assert.False(collection.Contains(new TestCatalog("missing")));
        var copied = new ICatalog[1];
        collection.CopyTo(copied, 0);
        Assert.Same(catalog, copied[0]);
        Assert.Throws<NotSupportedException>(() => collection.Add(new TestCatalog("other")));
        Assert.Throws<NotSupportedException>(() => collection.Clear());
        Assert.Throws<NotSupportedException>(() => collection.Remove(catalog));
    }

    [Fact]
    public async Task TemporaryCatalogIsAddedToCollection()
    {
        ICatalogCollection catalogs = new TestCatalogCollection(new TestCatalog("active"));

        var changes = new List<ICatalog>();
        catalogs.Changed += (_, changed) => changes.Add(changed);
        var temporary = catalogs.CreateTemporary();

        Assert.Same(temporary, Assert.Single(changes));
        Assert.Same(temporary, catalogs[temporary.Id]);
        Assert.Contains(temporary, await catalogs.GetAll().ToArrayAsync());
    }

    [Fact]
    public void IndexerRejectsMissingCatalog()
    {
        ICatalogCollection catalogs = new TestCatalogCollection(new TestCatalog("active"));

        Assert.Throws<InvalidOperationException>(() => catalogs["missing"]);
    }

    [Fact]
    public void CatalogDefaultsExposeNoBackingFileFormatOrUnsavedChanges()
    {
        ICatalog catalog = new TestCatalog("active");

        Assert.Null(catalog.FileName);
        Assert.Null(catalog.FileFormatId);
        Assert.False(catalog.HasUnsavedChanges);
    }

    [Fact]
    public async Task ReadOnlyCatalogListExposesTheQueryableTransactionContract()
    {
        ICatalogCollection catalogs = new TestCatalogCollection(new TestCatalog("catalog"));

        await Assert.ThrowsAsync<NotSupportedException>(async () => await catalogs.InTransactionAsync<int>(
            _ => throw new InvalidOperationException("The callback must not run.")));
        Assert.Single(catalogs);
    }

    [Fact]
    public async Task LegacyCatalogsStillExposeTheirItemsWithoutTransactionSupport()
    {
        ICatalog catalog = new TestCatalog("catalog");

        await Assert.ThrowsAsync<NotSupportedException>(async () => await catalog.InTransactionAsync<int>(
            _ => throw new InvalidOperationException("The callback must not run.")));
        await Assert.ThrowsAsync<NotSupportedException>(async () => await catalog.Items.InTransactionAsync<int>(
            _ => throw new InvalidOperationException("The callback must not run.")));
        Assert.Empty(catalog.Items);
    }

    private sealed class TestCatalog(string id) : ICatalog, ICatalogItemsCollection
    {
        private IQueryable<CatalogItem> Queryable => Array.Empty<CatalogItem>().AsQueryable();

        public string Id => id;
        public PropertiesCollection Properties { get; } = new();
        public ICatalogItemsCollection Items => this;
        public event EventHandler<CatalogItem>? Changed { add { } remove { } }
        public Type ElementType => Queryable.ElementType;
        public System.Linq.Expressions.Expression Expression => Queryable.Expression;
        public IQueryProvider Provider => Queryable.Provider;
        public IEnumerator<CatalogItem> GetEnumerator() => Queryable.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public Task ReplaceAsync(IAsyncEnumerable<CatalogItem> documents,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();



        public Task SaveAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public void Dispose()
        {
        }
    }

    private sealed class TestCatalogCollection(params ICatalog[] catalogs) : ICatalogCollection
    {
        private readonly List<ICatalog> catalogs = [.. catalogs];

        public ICatalog Active => catalogs[0];
        public event EventHandler<ICatalog>? Changed;

        private IQueryable<ICatalog> Queryable => catalogs.AsQueryable();

        public ICatalog? FindById(string id)
        {
            ArgumentNullException.ThrowIfNull(id);
            return catalogs.FirstOrDefault(catalog => catalog.Id == id);
        }

        public ICatalog CreateTemporary()
        {
            var catalog = new TestCatalog("temp-" + Guid.NewGuid().ToString("N"));
            catalogs.Add(catalog);
            Changed?.Invoke(this, catalog);
            return catalog;
        }

        public Type ElementType => Queryable.ElementType;
        public System.Linq.Expressions.Expression Expression => Queryable.Expression;
        public IQueryProvider Provider => Queryable.Provider;
        public IEnumerator<ICatalog> GetEnumerator() => Queryable.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
