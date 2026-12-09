namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>The source and catalog destination selected in Add to List.</summary>
/// <param name="FolderType">A supported folder type ID advertised by the selected live source.</param>
/// <param name="CatalogPath">The path of the current catalog, or null when it has no saved path.</param>
/// <param name="CatalogParentId">The selected parent entry ID, or null for the catalog root.</param>
public sealed record LiveSourceCreateContext(string FolderType, string? CatalogPath, string? CatalogParentId);
