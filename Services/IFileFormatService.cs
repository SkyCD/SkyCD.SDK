using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;

namespace SkyCD.SDK.Services;

/// <summary>Routes partial catalog writes to file-format plugins.</summary>
/// <remarks>
/// Pass the original records from a single <see cref="ICatalogService.ReadDocumentsAsync"/> snapshot.
/// Each part can contain any subset of that snapshot. The host retains private catalog properties.
/// </remarks>
public interface IFileFormatService
{
    /// <summary>Gets the formats that support reading.</summary>
    IReadOnlyList<FileFormatDescriptor> ReadableFormats { get; }

    /// <summary>Gets the formats that support writing, including export-only formats.</summary>
    IReadOnlyList<FileFormatDescriptor> WritableFormats { get; }

    /// <summary>Gets the formats intended only for exporting.</summary>
    IReadOnlyList<FileFormatDescriptor> ExportOnlyFormats { get; }

    /// <summary>Gets the default output format for the source file name, if any.</summary>
    string? GetDefaultFormatId(string? sourceFileName);

    /// <summary>Assesses the combined data loss for the specified output parts.</summary>
    IReadOnlyList<FileFormatDataLossItem> AssessDataLoss(string formatId,
        IReadOnlyList<(string FileName, IReadOnlyList<CatalogRecord> Records)> parts, CancellationToken cancellationToken = default);

    /// <summary>Writes one part into a caller-provided stream. The caller retains stream ownership.</summary>
    Task WriteCatalogPartAsync(string formatId, string fileName, IReadOnlyList<CatalogRecord> records,
        Stream destination, CancellationToken cancellationToken = default);

    /// <summary>Publishes the specified parts in order, without replacing existing files.</summary>
    /// <remarks>
    /// The host controls staging and any elevation prompt. If cancellation occurs after publication begins,
    /// the result reports the files already published.
    /// </remarks>
    Task<(IReadOnlyList<long> PublishedPartSizes, bool CleanupFailed)> PublishAsync(string formatId,
        IReadOnlyList<(string FileName, IReadOnlyList<CatalogRecord> Records)> parts, string destinationDirectory, CancellationToken cancellationToken = default);
}
