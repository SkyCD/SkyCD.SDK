using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Provides remote file content for persisted catalog records owned by a plugin.</summary>
public interface ICatalogFileSource : IPluginCapability
{
    /// <summary>Checks whether the record identifies a legacy file the plugin can transfer.</summary>
    Task<bool> CanCopyFileAsync(CatalogRecord file, CancellationToken cancellationToken);

    /// <summary>Copies an eligible legacy file into the caller-owned destination stream.</summary>
    Task CopyFileAsync(CatalogRecord file, Stream destination, CancellationToken cancellationToken);

    /// <summary>Checks whether the file is eligible for inspection. The host supplies the expected MIME type in the record properties.</summary>
    bool CanInspect(CatalogRecord file);

    /// <summary>
    /// Copies validated content into the caller-owned destination and returns its MIME type.
    /// Returns null if the source cannot be inspected. Reports when the content download begins.
    /// </summary>
    Task<string?> CopyForInspectionAsync(CatalogRecord file, Stream destination,
        Action downloading, CancellationToken cancellationToken);
}
