using SkyCD.SDK.Metadata.Gathering;
using Xunit;

namespace SkyCD.SDK.Tests.Metadata.Gathering;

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
