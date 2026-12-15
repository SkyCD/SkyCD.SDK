using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Services;

/// <summary>A composable, read-only query over the active catalog.</summary>
/// <remarks>
/// Filters and sort keys support Id, Name, ParentId, Status, Size, and ChildrenCount.
/// Predicates support equality, inequality, numeric comparisons, and Boolean combinations of these.
/// Values can be literals or captured fields. Text comparisons are case-sensitive.
/// Each operation returns a new query. Apply filters and ordering before paging.
/// Unsupported expressions or operation sequences throw <see cref="NotSupportedException"/>.
/// </remarks>
public interface ICatalogDocumentQuery
{
    /// <summary>Adds a filter to the query.</summary>
    ICatalogDocumentQuery Where(Expression<Func<CatalogRecord, bool>> predicate);

    /// <summary>Sets the primary ascending sort key.</summary>
    ICatalogDocumentQuery OrderBy<TKey>(Expression<Func<CatalogRecord, TKey>> keySelector);

    /// <summary>Sets the primary descending sort key.</summary>
    ICatalogDocumentQuery OrderByDescending<TKey>(Expression<Func<CatalogRecord, TKey>> keySelector);

    /// <summary>Adds an ascending sort key after an existing sort key.</summary>
    ICatalogDocumentQuery ThenBy<TKey>(Expression<Func<CatalogRecord, TKey>> keySelector);

    /// <summary>Adds a descending sort key after an existing sort key.</summary>
    ICatalogDocumentQuery ThenByDescending<TKey>(Expression<Func<CatalogRecord, TKey>> keySelector);

    /// <summary>Skips records in the ordered result.</summary>
    ICatalogDocumentQuery Skip(int count);

    /// <summary>Limits the size of the result.</summary>
    ICatalogDocumentQuery Take(int count);

    /// <summary>Executes against the active catalog and returns only matching records.</summary>
    /// <remarks>
    /// Equal sort keys are ordered by ascending record ID. An absent catalog produces an empty result.
    /// Use <see cref="ICatalogService.ReadDocumentsAsync"/> when a complete catalog snapshot is needed.
    /// </remarks>
    Task<IReadOnlyList<CatalogRecord>> ToListAsync(CancellationToken cancellationToken = default);
}
