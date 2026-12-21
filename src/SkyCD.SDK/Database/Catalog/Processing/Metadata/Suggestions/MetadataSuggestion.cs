namespace SkyCD.SDK.Database.Catalog.Processing.Metadata.Suggestions;

/// <summary>One possible provider record.</summary>
/// <param name="ProviderId">Stable ID in the format expected by the provider's direct lookup.</param>
/// <param name="Title">Display title.</param>
/// <param name="Details">Distinguishing information, such as a year or work type, when available.</param>
/// <param name="IsExactTitleMatch">Whether the provider title matches the requested title exactly after normalization.</param>
/// <param name="CanApplyAutomatically">Whether the provider considers this candidate safe to apply without confirmation.</param>
public sealed record MetadataSuggestion(string ProviderId, string Title, string? Details,
    bool IsExactTitleMatch = false, bool CanApplyAutomatically = false);
