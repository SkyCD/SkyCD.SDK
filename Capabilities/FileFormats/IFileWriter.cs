using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Services;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Encodes catalog records in a file format.</summary>
public interface IFileWriter : IPluginCapability
{
    /// <summary>Gets the supported output format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Reports entry data that this output would lose.</summary>
    /// <remarks>
    /// The catalog is the read-only repository for this save, export, or split part.
    /// Use <see cref="IReadOnlyCatalogRepository.QueryDocuments"/> for store-side counts, filters, and projections.
    /// Use <see cref="IReadOnlyCatalogRepository.ReadDocumentsAsync"/> when the format must read every output record.
    /// </remarks>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
        IReadOnlyCatalogRepository catalog, CancellationToken cancellationToken = default) =>
        AssessDataLossAsync(fileName, catalog.ReadDocumentsAsync(cancellationToken), cancellationToken);

    /// <summary>Reports entry data that this output would lose from a forward-only record stream.</summary>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
        IAsyncEnumerable<CatalogRecord> records,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<FileFormatDataLossItem>>([]);
    }

    /// <summary>Creates and closes a fresh output file and returns its size in bytes.</summary>
    /// <param name="destinationPath">The path at which to create the file.</param>
    /// <param name="catalog">The read-only repository scoped to this output, including its catalog-wide metadata.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    /// <remarks>Writers preserve <see cref="IReadOnlyCatalogRepository.ReadDocumentsAsync"/> order when the format allows.</remarks>
    Task<long> WriteAsync(string destinationPath, IReadOnlyCatalogRepository catalog,
        CancellationToken cancellationToken = default) =>
        WriteAsync(destinationPath, catalog.ReadDocumentsAsync(cancellationToken), catalog.Metadata, cancellationToken);

    /// <summary>Creates and closes a fresh output file and returns its size in bytes.</summary>
    /// <param name="destinationPath">The path at which to create the file.</param>
    /// <param name="records">The forward-only stream. Writers preserve its order when the format allows.</param>
    /// <param name="metadata">Optional named catalog-wide metadata to include in the file.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    Task<long> WriteAsync(string destinationPath, IAsyncEnumerable<CatalogRecord> records,
        IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default);
}
