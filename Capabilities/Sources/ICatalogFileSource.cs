using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Provides remote file content for persisted catalog records owned by a plugin.</summary>
public interface ICatalogFileSource : IPluginCapability
{
    /// <summary>
    /// Opens a readable stream for the file. Return null if this plugin declines the record. Throw when an accepted source fails to open.
    /// The caller owns the stream. If the record supplies an expected MIME type, validate it before returning the stream.
    /// </summary>
    Task<Stream?> OpenCatalogItemAsStreamAsync(CatalogRecord file, CancellationToken cancellationToken = default);
}
