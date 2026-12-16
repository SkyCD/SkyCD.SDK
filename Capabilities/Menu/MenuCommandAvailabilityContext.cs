using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>Catalog state supplied to a menu contribution's availability check.</summary>
/// <param name="Selection">Catalog records selected in the active pane, or an empty list.</param>
/// <param name="HasCatalogEntries">Whether the active catalog is ready and contains at least one entry.</param>
public sealed record MenuCommandAvailabilityContext(IReadOnlyList<CatalogRecord> Selection, bool HasCatalogEntries);
