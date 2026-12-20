using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models.Search;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Describes a plugin action that accepts a reusable catalog search query.</summary>
/// <param name="Id">Stable action identifier.</param>
/// <param name="Title">Localized label for the action.</param>
/// <param name="ExecuteAsync">Executes the action with the current query.</param>
/// <param name="Order">Sort order among available actions.</param>
public sealed record SavedSearchAction(string Id, string Title,
    Func<AdvancedCatalogQuery, CancellationToken, Task> ExecuteAsync, int Order = 0);
