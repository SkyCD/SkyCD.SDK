using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.FileSystem.Temporary;

/// <summary>Provides operation-scoped paths for plugins that use file-based libraries.</summary>
public interface IPluginTemporaryFileService
{
    /// <summary>
    /// Reserves a file path in a private temporary directory. The caller creates the file and
    /// releases any open handles before disposing the lease.
    /// </summary>
    /// <param name="fileName">A single file name, including any extension required by the library.</param>
    IPluginTemporaryFileLease Create(string fileName);

    /// <summary>Creates a disposable workspace for operations that produce multiple files.</summary>
    /// <param name="parentDirectory">An existing parent directory, or null to use the system temporary directory.</param>
    IPluginTemporaryDirectoryLease CreateDirectory(string? parentDirectory = null);

    /// <summary>Copies the remaining stream contents to a temporary file and returns its lease.</summary>
    /// <param name="source">The readable stream. The caller retains ownership.</param>
    /// <param name="fileName">A single file name, including any extension required by the library.</param>
    /// <param name="cancellationToken">Cancels the copy and removes the partial file.</param>
    Task<IPluginTemporaryFileLease> CopyFromAsync(
        Stream source, string fileName, CancellationToken cancellationToken = default);
}
