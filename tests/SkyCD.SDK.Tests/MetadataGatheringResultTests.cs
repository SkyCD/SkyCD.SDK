using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class MetadataGatheringResultTests
{
    [Fact]
    public void SkippedInputIsDistinctFromFailure()
    {
        var result = MetadataGatheringResult.Skip("example");

        Assert.True(result.Skipped);
        Assert.False(result.Succeeded);
        Assert.Null(result.Error);
        Assert.Null(result.TargetCapture);
        Assert.False(MetadataGatheringResult.Failure("example", null, "Read failed").Skipped);
    }
}
