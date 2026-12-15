using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Extensions;

/// <summary>Collects assignments to plugin-owned catalog properties.</summary>
public sealed class CatalogUpdateSetters
{
    internal CatalogUpdateSetters() { }

    internal List<(Expression<Func<CatalogRecord, string?>> Property, string? Value)> Assignments { get; } = [];

    /// <summary>Sets a plugin text property to a constant value, or removes it when the value is null.</summary>
    public CatalogUpdateSetters SetProperty(Expression<Func<CatalogRecord, string?>> property, string? value)
    {
        ArgumentNullException.ThrowIfNull(property);
        Assignments.Add((property, value));
        return this;
    }
}
