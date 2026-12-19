using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>The item stream and catalog-wide metadata from a single file read.</summary>
/// <param name="Records">The forward-only stream of decoded catalog items.</param>
/// <param name="Metadata">
/// Catalog-wide values available after consuming <paramref name="Records"/>. Values remain valid after
/// the read finishes. Formats without catalog-wide data return an empty dictionary.
/// </param>
public sealed record FileReadResult(
    IAsyncEnumerable<CatalogItem> Records,
    IReadOnlyDictionary<string, object?> Metadata);
