using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Plugins;
using SkyCD.SDK.Sources.Exceptions;

namespace SkyCD.SDK.Sources;

/// <summary>Provides remote file content for persisted catalog items owned by a plugin.</summary>
public interface ICatalogFileSourceCapability : IPluginCapability
{
    /// <summary>
    /// Opens a readable stream owned by the caller. Validate the expected MIME type when the item supplies one.
    /// </summary>
    /// <exception cref="CatalogFileSourceNotSupportedException">This plugin does not serve the item.</exception>
    Task<Stream> OpenCatalogItemAsStreamAsync(CatalogItem file, CancellationToken cancellationToken = default);
}
