using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.FileFormats.Reading;

/// <summary>Reads a catalog file or directory into the supplied catalog.</summary>
public interface IFileReaderCapability : IPluginCapability
{
    /// <summary>Gets the supported input format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Populates the supplied catalog with the items and catalog-level properties from a single read.</summary>
    /// <param name="sourcePath">The file or directory to read.</param>
    /// <param name="catalog">The empty catalog to populate.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default);
}
