using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Extensions;

/// <summary>Enables atomic writes through a host-backed catalog LINQ query.</summary>
public interface ICatalogUpdateProvider
{
    /// <summary>Applies assignments to the matches of the query and returns the number of matching entries.</summary>
    Task<int> ExecuteUpdateAsync(Expression query,
        IReadOnlyList<(Expression<Func<CatalogRecord, string?>> Property, string? Value)> assignments,
        CancellationToken cancellationToken);
}
