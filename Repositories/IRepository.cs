using System.Collections.Generic;
using System.Linq;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Repositories;

/// <summary>Base contract for a typed repository over models exposed to repository queries.</summary>
/// <typeparam name="TModel">The model accessed through the repository.</typeparam>
public interface IRepository<TModel>
    where TModel : class, IModel
{
    /// <summary>Creates a query whose supported operations run in the repository's store.</summary>
    IQueryable<TModel> Query();

    /// <summary>Gets every model in the repository.</summary>
    IReadOnlyList<TModel> GetAll() => Query().ToList();
}
