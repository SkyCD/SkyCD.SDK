using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogRepositoryWriterTests
{
    [Fact]
    public async Task LegacyWriterOnlyReadsTheRepositoryWhenItEnumeratesRecords()
    {
        var repository = new Repository();
        IFileWriter writer = new StreamWriter();
        Assert.Empty(await writer.AssessDataLossAsync("catalog.test", repository));
        Assert.Equal(0, repository.Queries);
        Assert.Equal(1, await writer.WriteAsync("catalog.test", repository));
        Assert.Equal(1, repository.Queries);
    }

    private sealed class Repository : ICatalogReadRepository
    {
        public int Queries { get; private set; }

        public IQueryable<CatalogRecord> QueryDocuments()
        {
            Queries++;
            return new[] { new CatalogRecord("item", "Item", CatalogRecordKind.File) }.AsQueryable();
        }
    }

    private sealed class StreamWriter : IFileWriter
    {
        public FileFormatDescriptor SupportedFormat { get; } = new("test", "Test", [".test"], [], false, true);

        public async Task<long> WriteAsync(string destinationPath, IAsyncEnumerable<CatalogRecord> records,
            IReadOnlyDictionary<string, object?>? metadata = null, CancellationToken cancellationToken = default) =>
            await records.LongCountAsync(cancellationToken);
    }
}
