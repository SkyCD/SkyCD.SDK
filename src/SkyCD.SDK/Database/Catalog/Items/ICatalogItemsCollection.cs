using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog.Queries;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.Catalog.Items;

/// <summary>Queryable collection of items belonging to a catalog.</summary>
/// <remarks>A transaction started through this collection uses the owning catalog's database scope.</remarks>
public interface ICatalogItemsCollection : IQueryableCollection<CatalogItem, string>, ITransactionalDatabase
{
    /// <summary>Gets or replaces the item with the supplied catalog ID.</summary>
    /// <remarks>Reading returns the item found by <see cref="IQueryableCollection{T,TId}.FindById"/>; assigning replaces the existing item or inserts a new one.</remarks>
    new CatalogItem? this[string id]
    {
        get => FindById(id);
        set
        {
            ArgumentNullException.ThrowIfNull(id);
            ArgumentNullException.ThrowIfNull(value);
            if (!string.Equals(id, value.Id, StringComparison.Ordinal))
            {
                throw new ArgumentException("The item ID must match the index key.", nameof(value));
            }

            UpsertAsync(value).GetAwaiter().GetResult();
        }
    }

    bool ICollection<CatalogItem>.IsReadOnly => false;

    bool ICollection<CatalogItem>.Contains(CatalogItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return FindById(item.Id) is not null;
    }

    void ICollection<CatalogItem>.Add(CatalogItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        UpsertAsync(item).GetAwaiter().GetResult();
    }

    void ICollection<CatalogItem>.Clear() =>
        ReplaceAsync(Array.Empty<CatalogItem>().ToAsyncEnumerable()).GetAwaiter().GetResult();

    bool ICollection<CatalogItem>.Remove(CatalogItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return DeleteAsync(item.Id).GetAwaiter().GetResult();
    }

    /// <summary>Finds a single item by catalog ID.</summary>
    /// <remarks>The lookup runs in the catalog store and does not load the full catalog.</remarks>
    CatalogItem? IQueryableCollection<CatalogItem, string>.FindById(string id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return this.Where(record => record.Id == id).Take(1).ToList().SingleOrDefault();
    }

    /// <summary>Atomically replaces the catalog items after the input stream has been consumed and validated.</summary>
    /// <remarks>The host authorizes replacement according to catalog ownership. Plugins may replace temporary catalogs they own.</remarks>
    Task ReplaceAsync(IAsyncEnumerable<CatalogItem> documents,
        CancellationToken cancellationToken = default);

    /// <summary>Inserts or replaces the item with the supplied catalog ID.</summary>
    async Task UpsertAsync(CatalogItem item, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        var records = await ReadItemsAsync(this, cancellationToken).ConfigureAwait(false);
        var index = records.FindIndex(record => string.Equals(record.Id, item.Id, StringComparison.Ordinal));
        if (index < 0)
        {
            records.Add(item);
        }
        else
        {
            records[index] = item;
        }
        await ReplaceAsync(records.ToAsyncEnumerable(), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes an item identified by its catalog ID and reports whether it existed.</summary>
    async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        var records = await ReadItemsAsync(this, cancellationToken).ConfigureAwait(false);
        if (records.RemoveAll(record => string.Equals(record.Id, id, StringComparison.Ordinal)) == 0)
        {
            return false;
        }
        await ReplaceAsync(records.ToAsyncEnumerable(), cancellationToken).ConfigureAwait(false);
        return true;
    }

    private static async Task<List<CatalogItem>> ReadItemsAsync(ICatalogItemsCollection items,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var records = new List<CatalogItem>();
        await foreach (var record in items.GetAll(cancellationToken).ConfigureAwait(false))
        {
            cancellationToken.ThrowIfCancellationRequested();
            records.Add(record);
        }

        return records;
    }
}
