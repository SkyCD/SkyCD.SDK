using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Extensions;

/// <summary>Asynchronous execution helpers for catalog LINQ queries.</summary>
public static class CatalogQueryExtensions
{
    /// <summary>Executes a catalog query asynchronously and collects its results.</summary>
    /// <exception cref="NotSupportedException">The query provider does not support asynchronous enumeration.</exception>
    public static Task<List<T>> ToListAsync<T>(this IQueryable<T> query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.Provider switch
        {
            ICatalogQueryProvider provider => provider.MaterializeAsync<T>(query.Expression, cancellationToken),
            _ when query is IAsyncEnumerable<T> asyncQuery => asyncQuery.ToListAsync(cancellationToken).AsTask(),
            _ => throw new NotSupportedException("The query does not support asynchronous enumeration.")
        };
    }
}
