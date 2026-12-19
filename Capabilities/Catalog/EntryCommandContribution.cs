using System;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>A per-entry command a plugin contributes to the browser/tree context menu for a single entry.</summary>
public sealed record EntryCommandContribution(string CommandId, string Title, int Order)
{
    /// <summary>Optional localized status-bar description of what this command does.</summary>
    public string? Description { get; init; }

    /// <summary>When supplied, every selected entry must satisfy this predicate.</summary>
    public Func<CatalogItem, bool>? AppliesTo { get; init; }
}
