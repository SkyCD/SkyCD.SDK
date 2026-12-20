using System;
using System.Collections.Generic;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Collections;

/// <summary>A read-only queryable history of committed catalog mutations.</summary>
public interface ICatalogActionLogCollection : IQueryableCollection<CatalogAction, string>
{
    bool ICollection<CatalogAction>.IsReadOnly => true;
    bool ICollection<CatalogAction>.Contains(CatalogAction item) => FindById(item.Id) is not null;
    void ICollection<CatalogAction>.Add(CatalogAction item) => throw new NotSupportedException("The action log is read-only.");
    void ICollection<CatalogAction>.Clear() => throw new NotSupportedException("The action log is read-only.");
    bool ICollection<CatalogAction>.Remove(CatalogAction item) => throw new NotSupportedException("The action log is read-only.");
}
