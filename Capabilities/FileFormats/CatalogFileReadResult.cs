using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>The record stream and catalog-wide metadata from a single file read.</summary>
/// <param name="Records">The forward-only stream of decoded catalog records.</param>
/// <param name="Metadata">
/// Catalog-wide values available after consuming <paramref name="Records"/>. Values remain valid after
/// the read finishes. Formats without catalog-wide data return an empty dictionary.
/// </param>
public sealed record CatalogFileReadResult(
    IAsyncEnumerable<CatalogRecord> Records,
    IReadOnlyDictionary<string, object?> Metadata);
