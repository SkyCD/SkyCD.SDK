using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Writes parts of a catalog snapshot in a selected file format.</summary>
public interface IFileFormatWriter
{
    /// <summary>Gets the selected output format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Assesses the combined data loss when writing the specified parts.</summary>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(
        IReadOnlyList<(string FileName, IAsyncEnumerable<CatalogRecord> Records)> parts,
        CancellationToken cancellationToken = default);

    /// <summary>Writes one part to a new file and returns its size in bytes.</summary>
    /// <param name="fileName">The logical output file name, which may differ from a temporary destination.</param>
    /// <param name="records">The original records selected from a single catalog snapshot.</param>
    /// <param name="destinationPath">The path where the writer creates the file.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    Task<long> WriteAsync(string fileName, IAsyncEnumerable<CatalogRecord> records, string destinationPath,
        CancellationToken cancellationToken = default);
}
