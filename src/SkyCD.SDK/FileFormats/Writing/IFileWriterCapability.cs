using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.DataLoss;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.FileFormats.Writing;

/// <summary>Encodes catalog items in a file format.</summary>
public interface IFileWriterCapability : IPluginCapability
{
    /// <summary>Gets the supported output format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Reports item and catalog-wide data that this output would lose, including catalog properties.</summary>
    /// <remarks>Aggregate counts directly while enumerating or querying the catalog. Report zero for a category
    /// that was assessed and has no loss. The host can use this to avoid adding a fallback warning for that category.</remarks>
    /// <param name="fileName">The intended output file name.</param>
    /// <param name="catalog">The catalog scoped to this output, including catalog-level properties and items. Query only the data the format requires.</param>
    /// <param name="cancellationToken">Cancels the assessment.</param>
    Task<FileFormatDataLossCollection> AssessDataLossAsync(string fileName,
        ICatalog catalog, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new FileFormatDataLossCollection());
    }

    /// <summary>Creates and closes a fresh output file and returns its size in bytes.</summary>
    /// <param name="destinationPath">The path at which to create the file.</param>
    /// <param name="catalog">The catalog scoped to this output, including catalog-level properties and items. Query only the data the format requires.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    Task<long> WriteAsync(string destinationPath, ICatalog catalog,
        CancellationToken cancellationToken = default);
}
