namespace SkyCD.SDK.Services;

/// <summary>The active Quick Find query and its catalog scope.</summary>
/// <param name="Query">The search text.</param>
/// <param name="SearchWholeCatalog">Whether the search covers the entire catalog.</param>
/// <param name="RootId">The selected folder ID, or null for the catalog root.</param>
public sealed record QuickFindState(string Query, bool SearchWholeCatalog, string? RootId);
