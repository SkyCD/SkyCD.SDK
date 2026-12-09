using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Reads downloadable files belonging to a registered live-source folder.</summary>
public interface ILiveSourceFileReader : ILiveSource
{
    /// <summary>Reports whether the supplied file represents downloadable content.</summary>
    /// <remarks>This runs while updating commands in the desktop host and must not perform I/O.</remarks>
    bool CanReadFile(CatalogRecord file);

    /// <summary>Writes the file to the destination stream. SkyCD owns the stream's lifetime.</summary>
    /// <param name="folder">The registered source folder with its configuration.</param>
    /// <param name="file">The file within that folder, without secret record properties.</param>
    /// <param name="destination">The stream provided by SkyCD.</param>
    /// <param name="cancellationToken">Cancels the transfer when requested or when the source unregisters.</param>
    Task CopyFileToAsync(CatalogRecord folder, CatalogRecord file, Stream destination, CancellationToken cancellationToken);
}
