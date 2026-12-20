using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Collections;

/// <summary>A read-only snapshot of a supplied catalog action history.</summary>
public sealed class CatalogActionLogSnapshot : ICatalogActionLogCollection
{
    private readonly IQueryable<CatalogAction> query;

    /// <summary>Copies the supplied actions for a catalog snapshot.</summary>
    public CatalogActionLogSnapshot(IEnumerable<CatalogAction> actions)
    {
        ArgumentNullException.ThrowIfNull(actions);
        query = actions.ToArray().AsQueryable();
    }

    /// <inheritdoc/>
    public event EventHandler<CatalogAction>? Changed { add { } remove { } }
    /// <inheritdoc/>
    public CatalogAction? FindById(string id) => query.SingleOrDefault(action => action.Id == id);
    /// <inheritdoc/>
    public Type ElementType => query.ElementType;
    /// <inheritdoc/>
    public Expression Expression => query.Expression;
    /// <inheritdoc/>
    public IQueryProvider Provider => query.Provider;
    /// <inheritdoc/>
    public IEnumerator<CatalogAction> GetEnumerator() => query.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
