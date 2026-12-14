using System.Collections.Generic;
using System.Threading;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Prepares catalog records for a write after the caller has accepted any reported data loss.</summary>
public interface IFileWriterPreparation : IFileWriter
{
    /// <summary>
    /// Projects the records using the same loss rules as <see cref="IFileWriter.AssessDataLossAsync"/>.
    /// Callers that require a strict write can call <see cref="IFileWriter.WriteAsync"/> directly.
    /// </summary>
    IAsyncEnumerable<CatalogRecord> PrepareRecordsForWriteAsync(IAsyncEnumerable<CatalogRecord> records,
        CancellationToken cancellationToken = default);
}
