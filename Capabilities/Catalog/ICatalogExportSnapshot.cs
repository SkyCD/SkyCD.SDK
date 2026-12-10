using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.FileFormats;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>A catalog service handle for reading and exporting one captured catalog state.</summary>
/// <remarks>
/// Records, format routing, and the data used to assess and write an export stay bound to the
/// snapshot when the active catalog changes. Protected values remain private to the host.
/// </remarks>
public interface ICatalogExportSnapshot
{
    /// <summary>Gets the catalog path at capture time, if it had been saved.</summary>
    string? CatalogPath { get; }

    /// <summary>Gets available output formats whose files SkyCD can reopen as catalogs.</summary>
    IReadOnlyList<FileFormatDescriptor> RewritableFormats { get; }

    /// <summary>Gets the host's default rewritable format ID, if any.</summary>
    string? DefaultFormatId { get; }

    /// <summary>Enumerates the snapshot's records in order with protected properties omitted.</summary>
    IAsyncEnumerable<CatalogRecord> ReadDocumentsAsync(CancellationToken cancellationToken = default);

    /// <summary>Assesses the combined data loss for the specified output parts.</summary>
    IReadOnlyList<FileFormatDataLossItem> AssessDataLoss(string formatId, IReadOnlyList<CatalogExportPart> parts,
        CancellationToken cancellationToken = default);

    /// <summary>Writes one part into a caller-provided stream. The caller retains stream ownership.</summary>
    Task WriteAsync(string formatId, CatalogExportPart part, Stream destination,
        CancellationToken cancellationToken = default);

    /// <summary>Serializes and publishes the specified parts in order, without replacing existing files.</summary>
    /// <remarks>
    /// The host controls staging and any elevation prompt. Only files encoded from the snapshot may be published.
    /// If cancellation occurs after publication begins, the result reports the files already published.
    /// </remarks>
    Task<CatalogExportPublication> PublishAsync(string formatId, IReadOnlyList<CatalogExportPart> parts,
        string destinationDirectory, CancellationToken cancellationToken = default);
}
