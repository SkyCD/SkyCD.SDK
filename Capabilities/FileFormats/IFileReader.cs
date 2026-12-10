using System.Collections.Generic;
using System.Threading;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Decodes a catalog file or directory into catalog records.</summary>
public interface IFileReader : IPluginCapability
{
    /// <summary>Gets the supported input format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Returns a forward-only record stream and catalog-wide metadata from the same read.</summary>
    /// <remarks>
    /// Consume the record stream before accessing the metadata. The metadata is empty for formats that
    /// do not carry catalog-wide data. Metadata values remain valid after the read finishes.
    /// </remarks>
    (IAsyncEnumerable<CatalogRecord> Records, IReadOnlyDictionary<string, object?> Metadata)
        ReadAsync(string sourcePath, CancellationToken cancellationToken = default);
}
