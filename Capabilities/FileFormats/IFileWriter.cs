using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Services;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Encodes catalog records in a file format.</summary>
public interface IFileWriter : IPluginCapability
{
    /// <summary>Gets the supported output format.</summary>
    FileFormatDescriptor SupportedFormat { get; }

    /// <summary>Reports entry data that this output would lose.</summary>
    /// <param name="fileName">The intended output file name.</param>
    /// <param name="catalog">The read-only repository for this output.</param>
    /// <param name="cancellationToken">Cancels the assessment.</param>
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
        ICatalogReadRepository catalog, CancellationToken cancellationToken = default) =>
        AssessDataLossAsync(fileName, Enumerate(catalog, cancellationToken), cancellationToken);

    /// <summary>Creates and closes a fresh output file and returns its size in bytes.</summary>
    /// <param name="destinationPath">The path at which to create the file.</param>
    /// <param name="catalog">The read-only repository scoped to this output. Query only the data the format requires.</param>
    /// <param name="metadata">Optional named catalog-wide metadata to include in the file.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    Task<long> WriteAsync(string destinationPath, ICatalogReadRepository catalog,
        IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default) =>
        WriteAsync(destinationPath, Enumerate(catalog, cancellationToken), metadata, cancellationToken);

    /// <summary>Reports entry data that this output would lose for an existing stream-based writer.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
        IAsyncEnumerable<CatalogRecord> records,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<FileFormatDataLossItem>>([]);
    }

    /// <summary>Creates a file using the legacy forward-only records contract.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    Task<long> WriteAsync(string destinationPath, IAsyncEnumerable<CatalogRecord> records,
        IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default) =>
        Task.FromException<long>(new NotSupportedException("This writer requires a catalog repository."));

    private static async IAsyncEnumerable<CatalogRecord> Enumerate(ICatalogReadRepository catalog,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        await foreach (var record in catalog.ReadDocumentsAsync(cancellationToken).WithCancellation(cancellationToken)
                           .ConfigureAwait(false))
        {
            yield return record;
        }
    }
}
