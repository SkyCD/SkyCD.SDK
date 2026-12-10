using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;

namespace SkyCD.SDK.Services;

/// <summary>Finds file-format readers and routes partial catalog writes to file-format plugins.</summary>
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

    /// <summary>Gets the active catalog's format when writable, or the highest-priority writable format.</summary>
    string? DefaultWritingFormatId { get; }

    /// <summary>Gets the active catalog's format when eligible for export, or the highest-priority export format.</summary>
    string? DefaultExportFormatId { get; }

    /// <summary>Gets the installed reader for the specified file name.</summary>
    IFileFormatPluginCapability GetReader(string fileName);

    /// <summary>Assesses the combined data loss for the specified output parts.</summary>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string formatId,
        IReadOnlyList<(string FileName, IAsyncEnumerable<CatalogRecord> Records)> parts, CancellationToken cancellationToken = default);

    /// <summary>Writes one part to a new file and returns its size in bytes.</summary>
    Task<long> WriteCatalogPartAsync(string formatId, string fileName, IAsyncEnumerable<CatalogRecord> records,
        string destinationPath, CancellationToken cancellationToken = default);

    /// <summary>Gets the size in bytes that a part would occupy when written in the selected format.</summary>
    Task<long> MeasureCatalogPartAsync(string formatId, string fileName, IAsyncEnumerable<CatalogRecord> records,
        CancellationToken cancellationToken = default);
}
