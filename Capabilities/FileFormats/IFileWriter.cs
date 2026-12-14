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

    /// <summary>Whether property names that differ only by case can both be written.</summary>
    bool SupportsExactPropertyNames => false;

    /// <summary>Whether the writer preserves a named catalog-wide metadata section.</summary>
    bool SupportsCatalogMetadata(string name) => false;

    /// <summary>Whether a catalog-wide loss is already handled by this format's import or export policy.</summary>
    bool HandlesCatalogScopeLoss(FileFormatDataLossItem item) => false;

    /// <summary>Reports entry data that this output would lose.</summary>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
        IAsyncEnumerable<CatalogRecord> records,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<FileFormatDataLossItem>>([]);
    }

    /// <summary>Creates and closes a fresh output file and returns its size in bytes.</summary>
    /// <param name="destinationPath">The path at which to create the file.</param>
    /// <param name="records">The forward-only stream. Writers preserve its order when the format allows.</param>
    /// <param name="metadata">Optional named catalog-wide metadata to include in the file.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    Task<long> WriteAsync(string destinationPath, IAsyncEnumerable<CatalogRecord> records,
        IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default);

    /// <summary>Writes records after the caller has accepted any reported data loss.</summary>
    Task<long> WriteAsync(string destinationPath, IAsyncEnumerable<CatalogRecord> records,
        IReadOnlyDictionary<string, object?>? metadata, bool allowDataLoss, CancellationToken cancellationToken = default) =>
        WriteAsync(destinationPath, records, metadata, cancellationToken);
}
