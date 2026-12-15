using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Extensions;

/// <summary>Asynchronous execution helpers for catalog LINQ queries.</summary>
public static class CatalogQueryExtensions
{
    /// <summary>Exposes the query's asynchronous sequence.</summary>
    /// <remarks>Each enumeration runs the query against the active catalog.</remarks>
    /// <exception cref="CatalogQueryAsyncEnumerationNotSupportedException">The query does not support asynchronous enumeration.</exception>
    public static IAsyncEnumerable<T> ToAsyncEnumerable<T>(this IQueryable<T> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query as IAsyncEnumerable<T>
            ?? throw new CatalogQueryAsyncEnumerationNotSupportedException();
    }

    /// <summary>Executes a catalog query asynchronously and collects its results.</summary>
    /// <exception cref="CatalogQueryAsyncEnumerationNotSupportedException">The query does not support asynchronous enumeration.</exception>
    public static Task<List<T>> ToListAsync<T>(this IQueryable<T> query, CancellationToken cancellationToken = default) =>
        query.ToAsyncEnumerable().ToListAsync(cancellationToken).AsTask();
}
