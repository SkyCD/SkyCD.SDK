using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Reads or writes a catalog file through a typed record stream.</summary>
public interface ICatalogFileFormatPluginCapability : IPluginCapability
{
    /// <summary>Gets the supported file format and its read and write modes.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Decodes records and auxiliary sections from the source stream.</summary>
    /// <remarks>
    /// The caller retains stream ownership. A reader can report malformed data during enumeration.
    /// </remarks>
    IAsyncEnumerable<CatalogFileItem> ReadItemsAsync(FileFormatReadRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Encodes records and auxiliary sections into the supplied target stream.</summary>
    Task WriteCatalogAsync(CatalogFileWriteRequest request, CancellationToken cancellationToken = default);
}
