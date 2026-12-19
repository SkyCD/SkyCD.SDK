using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Services;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Encodes catalog records in a file format.</summary>
public interface IFileWriter : IPluginCapability
{
    /// <summary>Gets the supported output format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Reports entry and catalog-wide data that this output would lose.</summary>
    /// <param name="fileName">The intended output file name.</param>
    /// <param name="catalog">The read-only repository scoped to this output. Query only the data the format requires.</param>
    /// <param name="cancellationToken">Cancels the assessment.</param>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
        ICatalogReadRepository catalog, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<FileFormatDataLossItem>>([]);
    }

    /// <summary>Reports entry and catalog-wide data that this output would lose, including catalog metadata.</summary>
    /// <param name="fileName">The intended output file name.</param>
    /// <param name="catalog">The read-only repository scoped to this output. Query only the data the format requires.</param>
    /// <param name="metadata">Optional named catalog-wide metadata that would be passed to <see cref="WriteAsync"/>.</param>
    /// <param name="cancellationToken">Cancels the assessment.</param>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
        ICatalogReadRepository catalog, IReadOnlyDictionary<string, object?>? metadata,
        CancellationToken cancellationToken = default) =>
        AssessDataLossAsync(fileName, catalog, cancellationToken);

    /// <summary>Creates and closes a fresh output file and returns its size in bytes.</summary>
    /// <param name="destinationPath">The path at which to create the file.</param>
    /// <param name="catalog">The read-only repository scoped to this output. Query only the data the format requires.</param>
    /// <param name="metadata">Optional named catalog-wide metadata to include in the file.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    Task<long> WriteAsync(string destinationPath, ICatalogReadRepository catalog,
        IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default);
}
