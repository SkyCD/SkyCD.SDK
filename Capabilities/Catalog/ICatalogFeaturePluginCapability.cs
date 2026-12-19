using System;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Toolbars;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// Domain-neutral surface through which a catalog feature plugin decorates entries and contributes details
/// columns, advanced-search fields and per-entry Properties tabs. Implementations must
/// stay feature-agnostic: the host treats every contribution generically and names no specific feature.
/// </summary>
public interface ICatalogFeaturePluginCapability : IPluginCapability
{
    /// <summary>Raised when plugin-owned data changes so the host re-queries its decorations and columns.</summary>
    event EventHandler? DataChanged;

    /// <summary>Computes decorations for the given entries in one batch.</summary>
    IReadOnlyList<EntryDecoration> GetEntryDecorations(IReadOnlyList<CatalogItem> entries);

    /// <summary>Gets the details columns this plugin contributes.</summary>
    IReadOnlyList<DetailsColumnContribution> DetailsColumns { get; }

    /// <summary>Gets the advanced-search fields this plugin contributes.</summary>
    IReadOnlyList<AdvancedSearchFieldContribution> AdvancedSearchFields { get; }

    /// <summary>Gets switchable toolbars that reference this feature's context-menu commands.</summary>
    IReadOnlyList<ToolbarContribution> Toolbars => [];

    /// <summary>
    /// Raised when the plugin wants the host to open the entry's Properties dialog on one of its tabs.
    /// The host stays feature-agnostic; implementations without tabs never raise it.
    /// </summary>
    event EventHandler<EntryDetailsTabRequestEventArgs>? DetailsTabRequested
    {
        add { }
        remove { }
    }

    /// <summary>
    /// Gets the optional tabs this plugin embeds in the host's Properties dialog for the given entry.
    /// Return an empty list when the entry cannot host the plugin's surface.
    /// </summary>
    IReadOnlyList<EntryDetailsTabContribution> GetEntryDetailsTabs(CatalogItem entry) => [];
}
