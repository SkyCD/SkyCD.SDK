using System;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// An advanced-search field contributed by a plugin. Presence-only fields (no <see cref="SelectValue"/>)
/// are evaluated through <see cref="Matches"/>; fields with a selector expose that entry text so the host
/// can apply the ordinary text operators to it. The host exposes the field to the filter UI keyed by <see cref="Key"/>.
/// </summary>
public sealed record AdvancedSearchFieldContribution(
    string Key,
    string Title,
    Func<CatalogItem, bool> Matches,
    Func<CatalogItem, string?>? SelectValue = null);
