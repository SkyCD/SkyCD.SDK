using System.Threading;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Decodes a catalog file or directory into catalog items.</summary>
public interface IFileReader : IPluginCapability
{
    /// <summary>Gets the supported input format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Returns the items and catalog-wide metadata from a single read.</summary>
    FileReadResult ReadAsync(string sourcePath, CancellationToken cancellationToken = default);
}
