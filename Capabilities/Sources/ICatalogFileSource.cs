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

    /// <summary>
    /// Opens a readable stream for the file, or returns null if the source is unavailable.
    /// The caller owns the stream. For inspection, validate the content against the expected MIME type in the record properties.
    /// </summary>
    Task<Stream?> OpenCatalogItemAsStreamAsync(CatalogRecord file, CancellationToken cancellationToken,
        bool forInspection = false);

    /// <summary>Checks whether the file is eligible for inspection. The host supplies the expected MIME type in the record properties.</summary>
    bool CanInspect(CatalogRecord file);
}
