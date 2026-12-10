using System;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Supplies a format with the catalog records and sections to write.</summary>
public sealed class CatalogFileWriteRequest
{
    /// <summary>Gets a fresh destination path for the writer to create without replacing an existing file.</summary>
    public required string DestinationPath { get; init; }

    /// <summary>Gets optional file name metadata for the chosen output.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the forward-only sequence of records to serialize.</summary>
    public required IAsyncEnumerable<CatalogRecord> Records { get; init; }

    /// <summary>Gets the named catalog-wide sections to serialize alongside records.</summary>
    public IReadOnlyList<CatalogFileSection> Sections { get; init; } = [];

    /// <summary>Gets the optional progress reporter (0–100).</summary>
    public IProgress<int>? Progress { get; init; }

    /// <summary>Gets whether to keep the input order when the format supports it.</summary>
    public bool PreserveInputOrder { get; init; }
}
