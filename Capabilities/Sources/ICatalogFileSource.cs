using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Sources.Exceptions;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Provides remote file content for persisted catalog items owned by a plugin.</summary>
public interface ICatalogFileSource : IPluginCapability
{
    /// <summary>
    /// Opens a readable stream owned by the caller. Validate the expected MIME type when the item supplies one.
    /// </summary>
    /// <exception cref="CatalogFileSourceNotSupportedException">This plugin does not serve the item.</exception>
    Task<Stream> OpenCatalogItemAsStreamAsync(CatalogItem file, CancellationToken cancellationToken = default);
}
