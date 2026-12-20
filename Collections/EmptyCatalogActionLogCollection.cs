using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Collections;

internal sealed class EmptyCatalogActionLogCollection : ICatalogActionLogCollection
{
    public static ICatalogActionLogCollection Instance { get; } = new EmptyCatalogActionLogCollection();
    private static readonly IQueryable<CatalogAction> Query = Array.Empty<CatalogAction>().AsQueryable();
    public event EventHandler<CatalogAction>? Changed { add { } remove { } }
    public CatalogAction? FindById(string id) => null;
    public Type ElementType => Query.ElementType;
    public Expression Expression => Query.Expression;
    public IQueryProvider Provider => Query.Provider;
    public IEnumerator<CatalogAction> GetEnumerator() => Query.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
