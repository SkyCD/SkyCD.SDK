using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Encodes catalog records in a file format.</summary>
public interface IFileWriter : IPluginCapability
{
    /// <summary>Gets the supported output format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Reports the entry and catalog-wide data that this output would lose.</summary>
    /// <remarks>The default implementation reports the supplied catalog-wide losses.</remarks>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
        IAsyncEnumerable<CatalogRecord> records, IReadOnlyList<FileFormatDataLossItem>? catalogScope = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<FileFormatDataLossItem>>(catalogScope ?? []);
    }

    /// <summary>Creates and closes a fresh output file and returns its size in bytes.</summary>
    /// <param name="destinationPath">The path at which to create the file.</param>
    /// <param name="records">The forward-only stream. Writers preserve its order when the format allows.</param>
    /// <param name="metadata">Optional named catalog-wide metadata to include in the file.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    Task<long> WriteAsync(string destinationPath, IAsyncEnumerable<CatalogRecord> records,
        IReadOnlyDictionary<string, JsonElement>? metadata = null, CancellationToken cancellationToken = default);
}
