using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using SkyCD.SDK.Catalog.Contributions.Columns.Exceptions;
using SkyCD.SDK.Catalog.Items;

namespace SkyCD.SDK.Catalog.Contributions.Columns;

/// <summary>A catalog feature's details column and corresponding advanced-search field.</summary>
public interface IDetailsColumn
{
    /// <summary>The stable identifier used by column settings and saved searches.</summary>
    string Key { get; }

    /// <summary>The localized column and search field title.</summary>
    string Title { get; }

    /// <summary>The column's relative display order.</summary>
    int Order { get; }

    /// <summary>Whether the contribution appears in the details list. Search-only fields return false.</summary>
    bool IsVisibleInDetails => true;

    /// <summary>The comparison methods this column supports when building search expressions.</summary>
    IReadOnlyCollection<CatalogComparisonMethod> SupportedExpressions { get; }

    /// <summary>Gets the display value for an item. A null result renders as blank.</summary>
    string? GetValue(CatalogItem item);

    /// <summary>Builds a predicate to apply to the catalog search query.</summary>
    /// <param name="comparisonMethod">The comparison operator to apply.</param>
    /// <param name="searchTerm">The search text, or an empty string for presence comparisons.</param>
    /// <returns>A composable predicate.</returns>
    /// <exception cref="UnsupportedCatalogComparisonException">The column does not support the comparison.</exception>
    Expression<Func<CatalogItem, bool>> BuildFilter(CatalogComparisonMethod comparisonMethod, string searchTerm);
}
