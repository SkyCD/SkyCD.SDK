using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Contributes actions for reusable catalog search queries.</summary>
public interface IProvidesSavedSearchActions : IPluginCapability
{
    /// <summary>Gets the actions offered when a catalog search is available.</summary>
    IReadOnlyList<SavedSearchAction> SavedSearchActions { get; }
}
