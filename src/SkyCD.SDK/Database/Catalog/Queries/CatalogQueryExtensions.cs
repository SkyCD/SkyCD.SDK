using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Database.Catalog.Queries.Exceptions;

namespace SkyCD.SDK.Database.Catalog.Queries;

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

    /// <summary>Atomically sets shared catalog properties on all matching entries.</summary>
    /// <remarks>
    /// Use Where to select items and SetProperty with a Properties indexer to assign JSON-compatible values.
    /// Cast the indexed property to string in a predicate to filter on its old text value. The operation returns the number of
    /// updated entries, or zero if the query's catalog is no longer active.
    /// </remarks>
    public static Task<int> ExecuteUpdateAsync(this IQueryable<CatalogItem> query,
        Action<CatalogUpdateSetters> setProperties, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(setProperties);
        cancellationToken.ThrowIfCancellationRequested();
        var setters = new CatalogUpdateSetters();
        setProperties(setters);
        if (setters.Assignments.Count == 0)
        {
            throw new ArgumentException("At least one property assignment is required.", nameof(setProperties));
        }

        var operation = Expression.Call(typeof(CatalogQueryExtensions), nameof(ExecuteUpdateAsync), Type.EmptyTypes,
            query.Expression, Expression.Constant(setters.Assignments.ToArray()), Expression.Constant(cancellationToken));
        return query.Provider.Execute<Task<int>>(operation);
    }

    // The provider translates this overload from the expression tree.
    private static Task<int> ExecuteUpdateAsync(IQueryable<CatalogItem> query,
        (Expression<Func<CatalogItem, object?>> Property, object? Value)[] assignments,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException("The catalog query provider does not support updates.");
}
