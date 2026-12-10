using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Decodes a catalog file or directory into catalog records.</summary>
public interface IFileReader : IPluginCapability
{
    /// <summary>Gets the supported input format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Reads records in encounter order in a single pass.</summary>
    /// <param name="sourcePath">The file or directory to read.</param>
    /// <param name="readMetadata">
    /// Optional receiver for named catalog-wide metadata encountered during enumeration.
    /// The reader must supply values that remain valid after enumeration advances.
    /// </param>
    /// <param name="cancellationToken">Cancels the read.</param>
    IAsyncEnumerable<CatalogRecord> ReadAsync(string sourcePath, Action<string, JsonElement>? readMetadata = null,
        CancellationToken cancellationToken = default);
}
