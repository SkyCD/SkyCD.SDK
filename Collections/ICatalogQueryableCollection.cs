using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models;
using SkyCD.SDK.Repositories;

namespace SkyCD.SDK.Collections;

/// <summary>Queryable collection of catalog records addressable by identifier.</summary>
/// <typeparam name="T">The catalog record type.</typeparam>
public interface ICatalogQueryableCollection<T> : IQueryable<T>, ICollection<T>, IRepository<T>
    where T : class, IModel
{
    IQueryable<T> IRepository<T>.Query() => this;

    /// <summary>Gets the record with the supplied identifier.</summary>
    T? this[string id] { get => FindById(id); }

    /// <summary>Finds a single record by identifier.</summary>
    T? FindById(string id);

    int ICollection<T>.Count => Queryable.Count(this);

    void ICollection<T>.CopyTo(T[] array, int arrayIndex)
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

    /// <summary>Finds a single record by identifier asynchronously.</summary>
    async Task<T?> FindByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(id);
        cancellationToken.ThrowIfCancellationRequested();
        return await Task.Run(() => FindById(id), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Captures the records of this collection when called and returns their forward-only stream.</summary>
    /// <remarks>Changes to the collection after this call do not affect the returned records.</remarks>
    IAsyncEnumerable<T> GetAll(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var snapshot = this.AsEnumerable().Select(CheckCancellation).ToList();
        cancellationToken.ThrowIfCancellationRequested();
        return snapshot.ToAsyncEnumerable().Select(CheckCancellation);

        T CheckCancellation(T record)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return record;
        }
    }
}
