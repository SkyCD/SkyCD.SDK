using System;
using System.Collections.Generic;
using System.Threading;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Decodes a catalog file or directory into records and auxiliary sections.</summary>
public interface IFileReader : IPluginCapability
{
    /// <summary>Gets the supported input format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Reads records and sections from the source path in encounter order.</summary>
    IAsyncEnumerable<CatalogFileItem> ReadAsync(string sourcePath, IProgress<int>? progress = null,
        CancellationToken cancellationToken = default);
}
