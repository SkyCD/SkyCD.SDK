using System;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>
/// Context passed to menu command execution.
/// </summary>
public sealed class MenuCommandContext
{
    /// <summary>
    /// Gets active catalog identifier.
    /// </summary>
    public Guid? ActiveCatalogId { get; init; }

    /// <summary>
    /// Gets selected node identifier.
    /// </summary>
    public long? SelectedNodeId { get; init; }

    /// <summary>Gets the catalog records selected in the active pane.</summary>
    public IReadOnlyList<CatalogRecord> Selection { get; init; } = [];

    /// <summary>
    /// Gets optional extension payload from host.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Properties { get; init; }

    /// <summary>Optional reporter for progress from 0 to 100. The host clears progress when the command ends.</summary>
    public IProgress<int>? Progress { get; init; }

    /// <summary>
    /// Gets host actions that plugins are allowed to invoke.
    /// </summary>
    public IHostCommandApi? HostApi { get; init; }
}