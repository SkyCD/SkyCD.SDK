using System.Collections.Generic;
using System.Threading;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Provides the line grammar used by legacy SkyCD text catalogs.</summary>
public interface ILegacyCatalogLineCodec : IPluginCapability
{
    /// <summary>Parses a text catalog line, or returns null for a blank line or comment.</summary>
    (string Path, long? SizeBytes, bool IsDirectory)? ParseTextLine(string line);

    /// <summary>Checks that the supplied entries can be written as text catalog lines.</summary>
    void ValidateForWrite(IEnumerable<(string Path, long? SizeBytes)> entries, CancellationToken cancellationToken);

    /// <summary>Formats one catalog entry as a text catalog line.</summary>
    string Format(string path, long? sizeBytes);
}
