using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Sources.Live;

/// <summary>A live source that can transfer files from its registered catalog folders.</summary>
public interface ILiveSourceFileTransferCapability : ILiveSourceCapability
{
    /// <summary>Copies the contents of a file in a registered live source to a caller-owned writable stream.</summary>
    /// <param name="path">The registered source path identifying the file.</param>
    /// <param name="destination">Writable stream owned by the caller.</param>
    /// <param name="cancellationToken">Cancels the transfer.</param>
    Task CopyFileToAsync(string path, Stream destination, CancellationToken cancellationToken);
}
