using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Provides remote file content for persisted catalog records owned by a plugin.</summary>
public interface ICatalogFileSource : IPluginCapability
{
    /// <summary>
    /// Opens a readable stream for the file, or returns null if the plugin cannot provide it.
    /// The caller owns the stream. If the record supplies an expected MIME type, validate it before returning the stream.
    /// </summary>
    Task<Stream?> OpenCatalogItemAsStreamAsync(CatalogRecord file, CancellationToken cancellationToken = default);

    /// <summary>Checks whether the file is eligible for inspection. The host supplies the expected MIME type in the record properties.</summary>
    bool CanInspect(CatalogRecord file);
}
