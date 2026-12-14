using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Provides remote file content for persisted catalog records owned by a plugin.</summary>
public interface ICatalogFileSource : IPluginCapability
{
    /// <summary>Checks whether the record and its parent identify a legacy file the plugin can transfer.</summary>
    bool CanCopyFile(CatalogRecord file, CatalogRecord parent);

    /// <summary>Copies an eligible legacy file into the caller-owned destination stream.</summary>
    Task CopyFileAsync(CatalogRecord file, CatalogRecord parent, Stream destination, CancellationToken cancellationToken);

    /// <summary>Checks whether the file is eligible for inspection with the expected MIME type.</summary>
    bool CanInspect(CatalogRecord file, string expectedMimeType);

    /// <summary>
    /// Copies validated content into the caller-owned destination and returns its MIME type.
    /// Returns null if the source cannot be inspected. Reports when the content download begins.
    /// </summary>
    Task<string?> CopyForInspectionAsync(CatalogRecord file, string expectedMimeType, Stream destination,
        Action downloading, CancellationToken cancellationToken);
}
