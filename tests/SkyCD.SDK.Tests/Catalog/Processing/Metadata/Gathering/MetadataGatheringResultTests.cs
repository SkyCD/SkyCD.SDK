using SkyCD.SDK.Catalog.Processing.Metadata.Gathering;
using Xunit;

namespace SkyCD.SDK.Tests.Catalog.Processing.Metadata.Gathering;

public sealed class MetadataGatheringResultTests
{
    [Fact]
    public void SkippedInputIsDistinctFromSuccess()
    {
        var result = MetadataGatheringResult.Skip("example");

        Assert.True(result.Skipped);
        Assert.False(MetadataGatheringResult.Success("example").Skipped);
    }
}
