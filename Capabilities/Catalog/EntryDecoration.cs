namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// A per-entry visual decoration contributed by a feature plugin at projection time. The host renders
/// these on browser and tree entries without knowing what produced them.
/// </summary>
public sealed record EntryDecoration(
    string EntryId,
    string? BadgeText,
    string? BadgeIcon,
    string? Tooltip,
    bool Attention);
