using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Collections;
using SkyCD.SDK.Models;
using SkyCD.SDK.Properties;
using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogItemsCollectionTests
{
    [Fact]
    public void IndexerReadsAndReplacesItemsById()
    {
        var catalog = new MutableCatalog(
            new CatalogItem("first", "First", CatalogItemKind.File),
            new CatalogItem("second", "Second", CatalogItemKind.File));

        Assert.Equal("first", catalog.Items["first"]?.Id);
        Assert.Null(catalog.Items["missing"]);

        catalog.Items["first"] = new CatalogItem("first", "Updated", CatalogItemKind.File);
        catalog.Items["third"] = new CatalogItem("third", "Third", CatalogItemKind.File);

        Assert.Equal("Updated", catalog.Items["first"]?.Name);
        Assert.Equal("third", catalog.Items["third"]?.Id);
        Assert.Throws<ArgumentException>(() =>
            catalog.Items["first"] = new CatalogItem("other", "Other", CatalogItemKind.File));
    }

    [Fact]
    public void CollectionMembersOperateOnCatalogItems()
    {
        var catalog = new MutableCatalog(
            new CatalogItem("first", "First", CatalogItemKind.File),
            new CatalogItem("second", "Second", CatalogItemKind.File));
        ICollection<CatalogItem> items = catalog.Items;

        Assert.False(items.IsReadOnly);
        Assert.Equal(2, items.Count);
        Assert.True(items.Contains(new CatalogItem("first", "Different", CatalogItemKind.File)));

        var copied = new CatalogItem[2];
        items.CopyTo(copied, 0);
        Assert.Equal(["first", "second"], copied.Select(item => item.Id));

        items.Add(new CatalogItem("third", "Third", CatalogItemKind.File));
        Assert.Equal(3, items.Count);
        items.Add(new CatalogItem("second", "Replaced", CatalogItemKind.File));
        Assert.Equal(3, items.Count);
        Assert.Equal("Replaced", catalog.Items["second"]?.Name);

        Assert.True(items.Remove(new CatalogItem("first", "Missing fields", CatalogItemKind.File)));
        Assert.False(items.Remove(new CatalogItem("missing", "Missing", CatalogItemKind.File)));
        Assert.Equal(2, items.Count);

        items.Clear();
        Assert.Empty(catalog.Items);
    }

    [Fact]
    public void CollectionReportsAddedUpdatedAndRemovedItemsAfterChange()
    {
        var original = new CatalogItem("item", "Original", CatalogItemKind.File);
        var updated = original with { Name = "Updated" };
        var added = new CatalogItem("added", "Added", CatalogItemKind.File);
        IQueryableCollection<CatalogItem, string> items = new MutableCatalog(original).Items;
        var changes = new List<(CatalogItem Item, CatalogItem? Current)>();
        items.Changed += (_, item) => changes.Add((item, items.FindById(item.Id)));

        items.Add(updated);
        items.Add(added);
        items.Add(added);
        items.Remove(updated);
        items.Clear();

        Assert.Equal([(updated, updated), (added, added), (updated, null), (added, null)], changes);
    }

    private sealed class MutableCatalog : ICatalog, ICatalogItemsCollection
    {
        private List<CatalogItem> records;

        public MutableCatalog(params CatalogItem[] records)
        {
            this.records = [.. records];
        }

        public string Id => "catalog";
        public PropertiesCollection Properties { get; } = new();
        public ICatalogItemsCollection Items => this;
        public event EventHandler<CatalogItem>? Changed;
        private IQueryable<CatalogItem> Queryable => records.AsQueryable();

        public Type ElementType => Queryable.ElementType;
        public System.Linq.Expressions.Expression Expression => Queryable.Expression;
        public IQueryProvider Provider => Queryable.Provider;
        public IEnumerator<CatalogItem> GetEnumerator() => Queryable.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public Task SaveAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public async Task ReplaceAsync(IAsyncEnumerable<CatalogItem> documents,
            CancellationToken cancellationToken = default)
        {
            var replacement = new List<CatalogItem>();
            await foreach (var record in documents.ConfigureAwait(false))
            {
                cancellationToken.ThrowIfCancellationRequested();
                replacement.Add(record);
            }

            cancellationToken.ThrowIfCancellationRequested();
            var previous = records.ToDictionary(record => record.Id);
            var next = replacement.ToDictionary(record => record.Id);
            var changed = replacement.Where(record => !previous.TryGetValue(record.Id, out var old) || old != record)
                .Concat(records.Where(record => !next.ContainsKey(record.Id))).ToList();
            records = replacement;
            foreach (var record in changed)
            {
                Changed?.Invoke(this, record);
            }
        }

        public Task UpsertAsync(ICatalogMediaToken token, CatalogItem record,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task DeleteAsync(ICatalogMediaToken token, string sourceRecordId,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public void Dispose()
        {
        }
    }
}
