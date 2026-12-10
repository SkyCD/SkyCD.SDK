using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Reads the file selected by the file-format service.</summary>
public interface IFileReader
{
    /// <summary>Gets the detected file format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Reads the selected file.</summary>
    Task<FileFormatReadResult> ReadAsync(CancellationToken cancellationToken = default);
}
