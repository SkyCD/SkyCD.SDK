using SkyCD.SDK.Scanning.Metadata.Gathering;
using Xunit;

namespace SkyCD.SDK.Tests.Scanning.Metadata.Gathering;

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
