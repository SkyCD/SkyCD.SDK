using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using SkyCD.SDK.Database.ActionLog;

namespace SkyCD.SDK.Tests.Database.ActionLog;

internal sealed class TestActionLogCollection : IActionLogCollection
{
    private readonly List<IActionLogItem> entries = new();
    public event EventHandler<IActionLogItem>? Changed;
    public void Append(IActionLogItem entry)
    {
        entries.Add(entry);
        Changed?.Invoke(this, entry);
    }

    public IActionLogItem? FindById(Guid id) => entries.SingleOrDefault(entry => entry.Id == id);
    public Type ElementType => typeof(IActionLogItem);
    public Expression Expression => entries.AsQueryable().Expression;
    public IQueryProvider Provider => entries.AsQueryable().Provider;
    public IEnumerator<IActionLogItem> GetEnumerator() => entries.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
