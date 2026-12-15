using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Provides direct materialization for a catalog LINQ query.</summary>
/// <remarks>Each call returns a new result list owned by the caller.</remarks>
public interface ICatalogQueryProvider : IQueryProvider
{
    /// <summary>Executes the query and returns its materialized results.</summary>
    List<T> Materialize<T>(Expression expression, CancellationToken cancellationToken);

    /// <summary>Executes the query asynchronously and returns its materialized results.</summary>
    Task<List<T>> MaterializeAsync<T>(Expression expression, CancellationToken cancellationToken);
}
