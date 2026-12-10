namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Reports the result of publishing staged catalog files.</summary>
/// <param name="PublishedCount">The number of files published from the beginning of the part list.</param>
/// <param name="CleanupFailed">Whether the host could not completely clean up its temporary files.</param>
public sealed record CatalogExportPublication(int PublishedCount, bool CleanupFailed);
