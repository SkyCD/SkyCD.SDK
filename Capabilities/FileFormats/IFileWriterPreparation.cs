using System.Collections.Generic;
using System.Threading;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Prepares catalog records for a write after the caller has accepted any reported data loss.</summary>
public interface IFileWriterPreparation : IFileWriter
{
    /// <summary>Whether property names that differ only by case can both be written.</summary>
    bool SupportsExactPropertyNames => false;

    /// <summary>Whether the writer preserves a named catalog-wide metadata section.</summary>
    bool SupportsCatalogMetadata(string name) => false;

    /// <summary>Whether a catalog-wide loss is already handled by this format's import or export policy.</summary>
    bool HandlesCatalogScopeLoss(FileFormatDataLossItem item) => false;

    /// <summary>
    /// Projects the records using the same loss rules as <see cref="IFileWriter.AssessDataLossAsync"/>.
    /// Callers that require a strict write can call <see cref="IFileWriter.WriteAsync"/> directly.
    /// </summary>
    IAsyncEnumerable<CatalogRecord> PrepareRecordsForWriteAsync(IAsyncEnumerable<CatalogRecord> records,
        CancellationToken cancellationToken = default);
}
