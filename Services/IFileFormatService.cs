using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Services;

/// <summary>Routes catalog records to file-format plugins for writing.</summary>
public interface IFileFormatService
{
    /// <summary>Opens a writer for records already read from the catalog.</summary>
    /// <param name="records">The records available to write, captured by the caller before opening the writer.</param>
    /// <param name="sourceFileName">The source catalog name, if available, used to suggest an output format.</param>
    /// <param name="cancellationToken">Cancels preparation of the write operation.</param>
    ValueTask<ICatalogFileWriter> OpenCatalogWriterAsync(IReadOnlyList<CatalogRecord> records,
        string? sourceFileName = null, CancellationToken cancellationToken = default);
}
