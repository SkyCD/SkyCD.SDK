using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// Optional capability the host invokes after imported entries are written, so a feature plugin converts
/// plain entry properties into its own storage. This replaces the former hard-coded per-feature import
/// coupling in the catalog load path; the property keys are a plugin-to-plugin contract the core never sees.
/// </summary>
public interface ICatalogImportPluginCapability : IPluginCapability
{
    /// <summary>Converts freshly imported entries into the plugin's own storage and reports any warnings.</summary>
    /// <param name="entries">The entries written by the import.</param>
    /// <param name="cancellationToken">Cancels the pass; the host still isolates and bounds each plugin.</param>
    /// <returns>The import outcome, or null when the plugin had nothing to do.</returns>
    Task<ImportOutcome?> OnEntriesImportedAsync(
        IReadOnlyList<CatalogItem> entries,
        CancellationToken cancellationToken = default);
}
