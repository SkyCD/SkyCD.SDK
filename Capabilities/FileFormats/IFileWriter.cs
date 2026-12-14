using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Encodes catalog records in a file format.</summary>
public interface IFileWriter : IPluginCapability
{
    /// <summary>Gets the supported output format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Reports entry data that this output would lose.</summary>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
        IAsyncEnumerable<CatalogRecord> records,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<FileFormatDataLossItem>>([]);
    }

    /// <summary>Projects the encoded output size without creating an output file.</summary>
    /// <returns>A size projection, or <see langword="null"/> when unavailable.</returns>
    /// <remarks>
    /// An exact projection must match <see cref="WriteAsync"/> for the same file name, records and metadata.
    /// Throw the same format validation errors as the write when the input cannot be encoded.
    /// Callers may perform a trial write when the projection is unavailable or inexact.
    /// </remarks>
    Task<FileFormatSizeProjection?> ProjectSizeAsync(string fileName, IAsyncEnumerable<CatalogRecord> records,
        IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<FileFormatSizeProjection?>(null);
    }

    /// <summary>Creates and closes a fresh output file and returns its size in bytes.</summary>
    /// <param name="destinationPath">The path at which to create the file.</param>
    /// <param name="records">The forward-only stream. Writers preserve its order when the format allows.</param>
    /// <param name="metadata">Optional named catalog-wide metadata to include in the file.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    Task<long> WriteAsync(string destinationPath, IAsyncEnumerable<CatalogRecord> records,
        IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default);
}
