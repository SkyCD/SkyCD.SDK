using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class ReadOnlyCatalogWriterContractTests
{
    [Fact]
    public async Task RepositoryWritePassesSnapshotOrderAndMetadataToStreamWriters()
    {
        var writer = new StreamWriter();
        var catalog = new ProbeCatalog(["b", "a"], new Dictionary<string, object?> { ["tags"] = "kept" }, temporary: true);

        var length = await ((IFileWriter)writer).WriteAsync("part.ascd", catalog);

        Assert.Equal(2, length);
        Assert.Equal(["b", "a"], writer.Ids);
        Assert.Equal("kept", writer.Metadata!["tags"]);
        Assert.Equal(1, catalog.Reads);
    }

    [Fact]
    public async Task CountAssessmentDoesNotReadTheRecordStream()
    {
        var writer = new CountWriter();
        var catalog = new ProbeCatalog(["a", "b", "c"], metadata: null, temporary: false);

        var loss = await ((IFileWriter)writer).AssessDataLossAsync("part.ascd", catalog);

        Assert.Equal(3, Assert.Single(loss).AffectedCount);
        Assert.Equal(0, catalog.Reads);
    }

    private sealed class ProbeCatalog(IReadOnlyList<string> ids, IReadOnlyDictionary<string, object?>? metadata, bool temporary)
        : IReadOnlyCatalogRepository
    {
        public int Reads { get; private set; }
        public string? CatalogPath => temporary ? null : "catalog.ascd";
        public bool IsTemporary => temporary;
        public IReadOnlyDictionary<string, object?>? Metadata { get; } = metadata;

        public IQueryable<CatalogRecord> QueryDocuments() =>
            ids.Select(id => new CatalogRecord(id, id, CatalogRecordKind.File)).AsQueryable();

        public async IAsyncEnumerable<CatalogRecord> ReadDocumentsAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            Reads++;
            foreach (var id in ids)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return new CatalogRecord(id, id, CatalogRecordKind.File);
                await Task.Yield();
            }
        }
    }

    private sealed class StreamWriter : IFileWriter
    {
        public List<string> Ids { get; } = [];
        public IReadOnlyDictionary<string, object?>? Metadata { get; private set; }
        public FileFormatDescriptor SupportedFormat =>
            new("probe", "Probe", [".probe"], ["application/octet-stream"], false, true);

        public async Task<long> WriteAsync(string destinationPath, IAsyncEnumerable<CatalogRecord> records,
            IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default)
        {
            Metadata = metadata;
            await foreach (var record in records.WithCancellation(cancellationToken))
            {
                Ids.Add(record.Id);
            }

            return Ids.Count;
        }
    }

    private sealed class CountWriter : IFileWriter
    {
        public FileFormatDescriptor SupportedFormat =>
            new("count", "Count", [".count"], ["application/octet-stream"], false, true);

        public Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
            IReadOnlyCatalogRepository catalog, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var count = catalog.QueryDocuments().Count();
            return Task.FromResult<IReadOnlyList<FileFormatDataLossItem>>([
                new("entries", "count", count)
            ]);
        }

        public Task<long> WriteAsync(string destinationPath, IAsyncEnumerable<CatalogRecord> records,
            IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(0L);
    }
}
