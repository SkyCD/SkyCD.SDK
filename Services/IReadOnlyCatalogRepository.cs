using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Services;

/// <summary>
/// Read-only view of one save, export, or split part.
/// </summary>
/// <remarks>
/// <see cref="QueryDocuments"/> follows the same store rules as <see cref="ICatalogService.QueryDocuments"/>.
/// Unsupported expressions throw <see cref="System.NotSupportedException"/> when executed.
/// <see cref="ReadDocumentsAsync"/> preserves the output order, paths, parent ids, and redaction of this scope.
/// </remarks>
public interface IReadOnlyCatalogRepository
{
    /// <summary>Gets the path of the catalog this output came from, or null when the catalog has not been saved.</summary>
    string? CatalogPath { get; }

    /// <summary>Gets a value indicating whether this view is a temporary catalog or a split part.</summary>
    bool IsTemporary { get; }

    /// <summary>Gets catalog-wide metadata included with this output, or null when the output has none.</summary>
    IReadOnlyDictionary<string, object?>? Metadata { get; }

    /// <summary>Creates a query whose filters, ordering, paging, and scalar operations run in the catalog store.</summary>
    IQueryable<CatalogRecord> QueryDocuments();

    /// <summary>Returns the forward-only records for this output.</summary>
    /// <remarks>Changes to the catalog after the repository is created do not affect the returned records.</remarks>
    IAsyncEnumerable<CatalogRecord> ReadDocumentsAsync(CancellationToken cancellationToken = default);
}
