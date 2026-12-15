using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>A status definition supplied by a catalog feature.</summary>
/// <param name="Id">Stable identifier for the definition.</param>
/// <param name="Name">Display name.</param>
/// <param name="IconGlyph">Optional icon key or glyph.</param>
/// <param name="IconColor">Optional icon color.</param>
/// <param name="EntryKinds">Entry kinds to which the status applies.</param>
public sealed record CatalogStatusDefinition(string Id, string Name, string? IconGlyph, string? IconColor,
    IReadOnlyList<CatalogRecordKind> EntryKinds);
