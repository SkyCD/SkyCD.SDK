using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Extensions;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Collections;

/// <summary>Queryable collection of items belonging to a catalog.</summary>
public interface ICatalogItemsCollection : ICatalogQueryableCollection<CatalogItem>, ICollection<CatalogItem>
{
    /// <summary>Gets or replaces the item with the supplied catalog ID.</summary>
    /// <remarks>Reading returns the item found by <see cref="ICatalogQueryableCollection{T}.FindById"/>; assigning replaces the existing item or inserts a new one.</remarks>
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

            ReplaceItemAsync(this, value).GetAwaiter().GetResult();
        }
    }

    int ICollection<CatalogItem>.Count => Queryable.Count(this);

    bool ICollection<CatalogItem>.IsReadOnly => false;

    bool ICollection<CatalogItem>.Contains(CatalogItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return FindById(item.Id) is not null;
    }

    void ICollection<CatalogItem>.CopyTo(CatalogItem[] array, int arrayIndex)
    {
        ArgumentNullException.ThrowIfNull(array);
        ArgumentOutOfRangeException.ThrowIfNegative(arrayIndex);
        var index = arrayIndex;
        foreach (var record in this)
        {
            if (index >= array.Length)
            {
                throw new ArgumentException("The destination array is too small.", nameof(array));
            }

            array[index++] = record;
        }
    }

    void ICollection<CatalogItem>.Add(CatalogItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        ReplaceItemAsync(this, item).GetAwaiter().GetResult();
    }

    void ICollection<CatalogItem>.Clear() =>
        ReplaceAsync(Array.Empty<CatalogItem>().ToAsyncEnumerable()).GetAwaiter().GetResult();

    bool ICollection<CatalogItem>.Remove(CatalogItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var existing = ReadItemsAsync(this, CancellationToken.None).GetAwaiter().GetResult();
        if (existing.RemoveAll(record => string.Equals(record.Id, item.Id, StringComparison.Ordinal)) == 0)
        {
            return false;
        }

        ReplaceAsync(existing.ToAsyncEnumerable()).GetAwaiter().GetResult();
        return true;
    }

    /// <summary>Finds a single item by catalog ID.</summary>
    /// <remarks>The lookup runs in the catalog store and does not load the full catalog.</remarks>
    CatalogItem? ICatalogQueryableCollection<CatalogItem>.FindById(string id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return this.Where(record => record.Id == id).Take(1).ToList().SingleOrDefault();
    }

    /// <summary>Atomically replaces the catalog items after the input stream has been consumed and validated.</summary>
    /// <remarks>The host authorizes replacement according to catalog ownership. Plugins may replace temporary catalogs they own.</remarks>
    Task ReplaceAsync(IAsyncEnumerable<CatalogItem> documents,
        CancellationToken cancellationToken = default);

    /// <summary>Inserts or updates the source item with the supplied ID within the token's folder.</summary>
    /// <remarks>
    /// SkyCD controls the resulting catalog ID and parent. Committed inserts enter the metadata pipeline
    /// when collection is enabled.
    /// Upserting the registered folder's own ID as a folder item updates the supplied fields within
    /// its nested live source configuration.
    /// SkyCD protects declared secrets and preserves the folder's placement and host-managed settings.
    /// A null configuration field value removes that field.
    /// </remarks>
    Task UpsertAsync(ICatalogMediaToken token, CatalogItem record, CancellationToken cancellationToken = default);

    /// <summary>Removes the source item with the supplied ID from the token's folder.</summary>
    Task DeleteAsync(ICatalogMediaToken token, string sourceRecordId,
        CancellationToken cancellationToken = default);

    private static async Task ReplaceItemAsync(ICatalogItemsCollection items, CatalogItem item,
        CancellationToken cancellationToken = default)
    {
        var records = await ReadItemsAsync(items, cancellationToken).ConfigureAwait(false);
        var index = records.FindIndex(record => string.Equals(record.Id, item.Id, StringComparison.Ordinal));
        if (index < 0)
        {
            records.Add(item);
        }
        else
        {
            records[index] = item;
        }

        await items.ReplaceAsync(records.ToAsyncEnumerable(), cancellationToken).ConfigureAwait(false);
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
