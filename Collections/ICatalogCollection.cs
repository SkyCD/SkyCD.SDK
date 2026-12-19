using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Collections;

/// <summary>Queryable collection of catalogs available to a plugin.</summary>
public interface ICatalogCollection : ICatalogQueryableCollection<ICatalog>, ICollection<ICatalog>
{
    /// <summary>Gets the application's current catalog.</summary>
    ICatalog Active { get; }

    /// <summary>Gets or opens the catalog with the supplied identifier.</summary>
    new ICatalog this[string catalogId]
    {
        get => FindById(catalogId) ?? throw new InvalidOperationException("The catalog is unavailable.");
    }

    int ICollection<ICatalog>.Count => Queryable.Count(this);

    bool ICollection<ICatalog>.IsReadOnly => true;

    bool ICollection<ICatalog>.Contains(ICatalog item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return this.Any(catalog => string.Equals(catalog.Id, item.Id, StringComparison.Ordinal));
    }

    void ICollection<ICatalog>.CopyTo(ICatalog[] array, int arrayIndex)
    {
        ArgumentNullException.ThrowIfNull(array);
        ArgumentOutOfRangeException.ThrowIfNegative(arrayIndex);
        var index = arrayIndex;
        foreach (var catalog in this)
        {
            if (index >= array.Length)
            {
                throw new ArgumentException("The destination array is too small.", nameof(array));
            }

            array[index++] = catalog;
        }
    }

    void ICollection<ICatalog>.Add(ICatalog item) =>
        throw new NotSupportedException("The catalog collection is read-only.");

    void ICollection<ICatalog>.Clear() =>
        throw new NotSupportedException("The catalog collection is read-only.");

    bool ICollection<ICatalog>.Remove(ICatalog item) =>
        throw new NotSupportedException("The catalog collection is read-only.");

    /// <summary>Creates a temporary catalog whose working storage is deleted on disposal.</summary>
    ICatalog CreateTemporaryCatalog();

    /// <summary>Selects the entry with this ID in its parent folder in the Contents view.</summary>
    /// <returns>True when the entry was selected. Hosts without a Contents view return false.</returns>
    Task<bool> SelectItemAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(false);
    }
}
