namespace SkyCD.SDK.Capabilities.Catalog.Search;

/// <summary>Describes a selectable plugin search field.</summary>
/// <param name="Key">Stable field identifier.</param>
/// <param name="Title">Localized field label.</param>
/// <param name="HasValue">Whether the field supports text comparisons.</param>
public sealed record AdvancedSearchField(string Key, string Title, bool HasValue);
