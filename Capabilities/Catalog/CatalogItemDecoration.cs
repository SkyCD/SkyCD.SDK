using System;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// A visual decoration contributed by a feature plugin. The host displays the badge for catalog items
/// for which <paramref name="IsSupported"/> returns true.
/// </summary>
public sealed record CatalogItemDecoration(
    Func<CatalogItem, bool> IsSupported,
    string? BadgeText,
    string? BadgeIcon,
    string? Tooltip,
    bool Attention);
