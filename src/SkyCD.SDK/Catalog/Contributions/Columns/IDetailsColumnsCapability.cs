using System.Collections.Generic;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.Catalog.Contributions.Columns;

/// <summary>Contributes details columns and advanced-search fields.</summary>
public interface IDetailsColumnsCapability : IPluginCapability
{
    /// <summary>Gets the details columns and search-only fields this plugin contributes.</summary>
    IReadOnlyList<IDetailsColumn> DetailsColumns { get; }
}
