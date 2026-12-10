using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;

namespace SkyCD.SDK.Services;

/// <summary>Routes partial catalog writes to file-format plugins.</summary>
/// <remarks>
/// Pass the same list of records captured by <see cref="ICatalogService.ReadDocumentsAsync"/> to each call
/// in an export. Each part selects its records from that list. The host retains private catalog properties.
/// </remarks>
public interface IFileFormatService
{
    /// <summary>Gets output formats whose files SkyCD can reopen as catalogs.</summary>
    IReadOnlyList<FileFormatDescriptor> GetRewritableFormats(IReadOnlyList<CatalogRecord> records);

    /// <summary>Gets the default output format for the source file name, if any.</summary>
    string? GetDefaultFormatId(IReadOnlyList<CatalogRecord> records, string? sourceFileName);

    /// <summary>Assesses the combined data loss for the specified output parts.</summary>
    IReadOnlyList<FileFormatDataLossItem> AssessDataLoss(IReadOnlyList<CatalogRecord> records, string formatId,
        IReadOnlyList<CatalogExportPart> parts, CancellationToken cancellationToken = default);

    /// <summary>Writes one part into a caller-provided stream. The caller retains stream ownership.</summary>
    Task WriteCatalogPartAsync(IReadOnlyList<CatalogRecord> records, string formatId, CatalogExportPart part,
        Stream destination, CancellationToken cancellationToken = default);

    /// <summary>Publishes the specified parts in order, without replacing existing files.</summary>
    /// <remarks>
    /// The host controls staging and any elevation prompt. If cancellation occurs after publication begins,
    /// the result reports the files already published.
    /// </remarks>
    Task<CatalogExportPublication> PublishAsync(IReadOnlyList<CatalogRecord> records, string formatId,
        IReadOnlyList<CatalogExportPart> parts, string destinationDirectory, CancellationToken cancellationToken = default);
}
