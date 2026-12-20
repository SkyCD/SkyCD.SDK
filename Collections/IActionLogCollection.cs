using System;
using System.Collections.Generic;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Collections;

/// <summary>A read-only queryable history of committed model mutations.</summary>
public interface IActionLogCollection : IQueryableCollection<IActionLogItem, string>
{
    bool ICollection<IActionLogItem>.IsReadOnly => true;
    bool ICollection<IActionLogItem>.Contains(IActionLogItem item) => FindById(item.Id) is not null;
    void ICollection<IActionLogItem>.Add(IActionLogItem item) => throw new NotSupportedException("The action log is read-only.");
    void ICollection<IActionLogItem>.Clear() => throw new NotSupportedException("The action log is read-only.");
    bool ICollection<IActionLogItem>.Remove(IActionLogItem item) => throw new NotSupportedException("The action log is read-only.");
}
