using System;
using System.Linq.Expressions;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>A catalog feature's details column and corresponding advanced-search field.</summary>
public interface IDetailsColumnContribution
{
    /// <summary>The stable identifier used by column settings and saved searches.</summary>
    string Key { get; }

    /// <summary>The localized column and search field title.</summary>
    string Title { get; }

    /// <summary>The column's relative display order.</summary>
    int Order { get; }

    /// <summary>Whether the contribution appears in the details list. Search-only fields return false.</summary>
    bool IsVisibleInDetails => true;

    /// <summary>Gets the display value for an item. A null result renders as blank.</summary>
    string? GetValue(CatalogItem item);

    /// <summary>Builds a predicate to apply to the catalog search query.</summary>
    /// <param name="comparisonMethod">The comparison operator identifier, such as Contains, Equals,
    /// NotEquals, StartsWith, EndsWith, IsPresent or IsMissing.</param>
    /// <param name="searchTerm">The search text, or an empty string for presence comparisons.</param>
    /// <returns>A composable predicate, or null if the comparison is unsupported.</returns>
    Expression<Func<CatalogItem, bool>>? BuildFilter(string comparisonMethod, string searchTerm);
}
