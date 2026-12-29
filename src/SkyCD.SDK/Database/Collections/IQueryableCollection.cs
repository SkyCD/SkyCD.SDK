using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog.Queries;

namespace SkyCD.SDK.Database.Collections;

/// <summary>Queryable collection of records addressable by identifier.</summary>
/// <typeparam name="T">The record type.</typeparam>
/// <typeparam name="TId">The record identifier type.</typeparam>
/// <remarks>
/// A transaction started through this collection uses the owning database's scope. Commands and queries
/// on other tables in that scope participate when they execute inside the transaction callback.
/// </remarks>
public interface IQueryableCollection<T, TId> : IQueryable<T>, ICollection<T>, ITransactionalDatabase
    where T : class, IModel<TId>
    where TId : notnull
{
    /// <summary>Occurs after a record is added, updated or removed from the collection.</summary>
    /// <remarks>The argument is the newly visible record for additions or updates, or the previous record for removals.
    /// Bulk changes notify once per affected record after the operation succeeds. Every handle for the same underlying
    /// collection receives changes within its authorized scope. Unsaved model edits, equivalent writes and unsuccessful
    /// operations do not raise this event. Handlers run after the change succeeds and cannot roll back that change.</remarks>
    event EventHandler<T>? Changed;

    /// <summary>Gets the record with the supplied identifier.</summary>
    T? this[TId id] { get => FindById(id); }

    /// <summary>Finds a single record by identifier.</summary>
    T? FindById(TId id);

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
    async Task<T?> FindByIdAsync(TId id, CancellationToken cancellationToken = default)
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
