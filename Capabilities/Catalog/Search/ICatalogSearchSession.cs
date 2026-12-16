using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Catalog.Search;

/// <summary>Searches a snapshot of the active catalog and manages its saved queries.</summary>
public interface ICatalogSearchSession
{
    /// <summary>Selected subtree ID. An empty value identifies the catalog root.</summary>
    string SubtreeId { get; }

    /// <summary>Returns the display name for a subtree, including a root selected by a saved query.</summary>
    string GetSubtreeLabel(string id);

    /// <summary>Fields contributed by enabled catalog plugins.</summary>
    IReadOnlyList<AdvancedSearchField> Fields { get; }

    /// <summary>Whether searches can be saved in the current catalog.</summary>
    bool CanSave { get; }

    /// <summary>Checks an invariant byte quantity accepted by the search engine.</summary>
    bool IsValidSize(string value);

    /// <summary>Evaluates all matches against the captured catalog. Paging settings are used when saving the query.</summary>
    Task<IReadOnlyList<AdvancedSearchMatch>> SearchAsync(AdvancedCatalogQuery query, CancellationToken cancellationToken);

    /// <summary>Lists saved catalog searches.</summary>
    IReadOnlyList<SavedCatalogSearch> GetSavedSearches();

    /// <summary>Loads a saved search definition.</summary>
    AdvancedCatalogQuery Load(string id);

    /// <summary>Creates a search with the given name.</summary>
    void Save(string name, AdvancedCatalogQuery query);

    /// <summary>Updates the definition of an existing saved search.</summary>
    void Update(string id, AdvancedCatalogQuery query);

    /// <summary>Opens a result in the catalog browser.</summary>
    void Navigate(string id);
}
