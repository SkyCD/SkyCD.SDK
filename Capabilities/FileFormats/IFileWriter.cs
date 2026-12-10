using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Encodes catalog records and auxiliary sections in a file format.</summary>
public interface IFileWriter : IPluginCapability
{
    /// <summary>Gets the supported output format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Assesses losses for the specified output parts when the writer supplies this analysis.</summary>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(
        IReadOnlyList<(string FileName, IAsyncEnumerable<CatalogRecord> Records)> parts,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<FileFormatDataLossItem>>([]);

    /// <summary>Creates and closes the requested file, returning its size in bytes.</summary>
    Task<long> WriteAsync(CatalogFileWriteRequest request, CancellationToken cancellationToken = default);
}
