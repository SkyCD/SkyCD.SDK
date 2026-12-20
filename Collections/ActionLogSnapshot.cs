using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Collections;

/// <summary>A read-only snapshot of a supplied action history.</summary>
public sealed class ActionLogSnapshot : IActionLogCollection
{
    private readonly IQueryable<IActionLogItem> query;

    /// <summary>Copies the supplied actions for a snapshot.</summary>
    public ActionLogSnapshot(IEnumerable<IActionLogItem> actions)
    {
        ArgumentNullException.ThrowIfNull(actions);
        query = actions.ToArray().AsQueryable();
    }

    /// <inheritdoc/>
    public event EventHandler<IActionLogItem>? Changed { add { } remove { } }
    /// <inheritdoc/>
    public IActionLogItem? FindById(string id) => query.SingleOrDefault(action => action.Id == id);
    /// <inheritdoc/>
    public Type ElementType => query.ElementType;
    /// <inheritdoc/>
    public Expression Expression => query.Expression;
    /// <inheritdoc/>
    public IQueryProvider Provider => query.Provider;
    /// <inheritdoc/>
    public IEnumerator<IActionLogItem> GetEnumerator() => query.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
