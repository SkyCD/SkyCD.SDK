using System.Threading;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Decodes a catalog file or directory into catalog records.</summary>
public interface IFileReader : IPluginCapability
{
    /// <summary>Gets the supported input format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Returns the records and catalog-wide metadata from a single read.</summary>
    CatalogFileReadResult ReadAsync(string sourcePath, CancellationToken cancellationToken = default);
}
