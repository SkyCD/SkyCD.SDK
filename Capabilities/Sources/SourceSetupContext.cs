namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Catalog selection captured when source setup begins.</summary>
/// <param name="CatalogPath">Selected catalog path, or null when no catalog is open.</param>
/// <param name="CatalogParentId">Selected virtual parent identifier, or null for the catalog root.</param>
public sealed record SourceSetupContext(string? CatalogPath, string? CatalogParentId);
