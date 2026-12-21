using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using SkyCD.SDK.Database.Catalog.Items;

namespace SkyCD.SDK.Database.Catalog.Queries;

/// <summary>Collects assignments to shared catalog properties.</summary>
public sealed class CatalogUpdateSetters
{
    internal CatalogUpdateSetters() { }

    internal List<(Expression<Func<CatalogItem, object?>> Property, object? Value)> Assignments { get; } = [];

    /// <summary>Sets a catalog property to a constant value, or removes it when the value is null.</summary>
    public CatalogUpdateSetters SetProperty(Expression<Func<CatalogItem, object?>> property, object? value)
    {
        ArgumentNullException.ThrowIfNull(property);
        Assignments.Add((property, value));
        return this;
    }
}
