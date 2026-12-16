namespace SkyCD.SDK.Capabilities.Catalog.Search;

/// <summary>A named query stored in the current catalog.</summary>
/// <param name="Id">Stable search identifier.</param>
/// <param name="Name">Search name.</param>
public sealed record SavedCatalogSearch(string Id, string Name);
