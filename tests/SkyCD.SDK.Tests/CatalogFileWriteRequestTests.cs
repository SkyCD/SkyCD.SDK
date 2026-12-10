using System.Linq;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogFileWriteRequestTests
{
    [Fact]
    public void LogicalNameAndDestinationCanDiffer()
    {
        var request = new CatalogFileWriteRequest
        {
            DestinationPath = "stage.tmp",
            FileName = "part.ascd",
            Records = AsyncEnumerable.Empty<CatalogRecord>(),
            PreserveInputOrder = true
        };

        Assert.Equal("stage.tmp", request.DestinationPath);
        Assert.Equal("part.ascd", request.FileName);
        Assert.True(request.PreserveInputOrder);
        Assert.Empty(request.Sections);
    }

    [Theory]
    [InlineData("SkyCD.SDK.Capabilities.FileFormats.IFileFormatPluginCapability")]
    [InlineData("SkyCD.SDK.Capabilities.FileFormats.ICatalogFileFormatPluginCapability")]
    public void CombinedCapabilitiesAreAbsent(string name) =>
        Assert.Null(typeof(IFileWriter).Assembly.GetType(name));
}
