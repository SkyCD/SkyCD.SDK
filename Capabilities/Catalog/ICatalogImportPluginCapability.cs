using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// Result of one plugin post-import pass: user-facing warnings and how many entries the plugin acted on.
/// A null result means the plugin found nothing to do.
/// </summary>
public sealed record ImportOutcome(IReadOnlyList<string> Warnings, int AffectedEntries);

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
        IReadOnlyList<CatalogRecord> entries,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Converts freshly imported entries and plugin-owned metadata sections into the plugin's storage.
    /// </summary>
    /// <param name="entries">The entries written by the import.</param>
    /// <param name="metadata">Catalog-level metadata sections from the imported file, keyed by section name.</param>
    /// <param name="cancellationToken">Cancels the pass; the host still isolates and bounds each plugin.</param>
    /// <returns>The import outcome, or null when the plugin had nothing to do.</returns>
    /// <remarks>The default implementation forwards to <see cref="OnEntriesImportedAsync"/>.</remarks>
    Task<ImportOutcome?> OnCatalogImportedAsync(
        IReadOnlyList<CatalogRecord> entries,
        IReadOnlyDictionary<string, JsonElement> metadata,
        CancellationToken cancellationToken = default) =>
        OnEntriesImportedAsync(entries, cancellationToken);

    /// <summary>
    /// Converts freshly imported entries and plugin-owned metadata sections for one catalog into the
    /// plugin's storage. The catalog id names the catalog being loaded or converted and is the id the host
    /// later passes to <see cref="ICatalogMetadataProvider.GetCatalogMetadata"/> when saving it again.
    /// </summary>
    /// <param name="entries">The entries written by the import.</param>
    /// <param name="metadata">Catalog-level metadata sections from the imported file, keyed by section name.</param>
    /// <param name="catalogId">The catalog identity the imported entries belong to.</param>
    /// <param name="cancellationToken">Cancels the pass; the host still isolates and bounds each plugin.</param>
    /// <returns>The import outcome, or null when the plugin had nothing to do.</returns>
    /// <remarks>The default implementation forwards to the metadata overload.</remarks>
    Task<ImportOutcome?> OnCatalogImportedAsync(
        IReadOnlyList<CatalogRecord> entries,
        IReadOnlyDictionary<string, JsonElement> metadata,
        string catalogId,
        CancellationToken cancellationToken = default) =>
        OnCatalogImportedAsync(entries, metadata, cancellationToken);
}
