using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class MediaMetadataImageTests
{
    [Fact]
    public async Task GathererWritesNumbersAndPreviewImagesToTheSameProperties()
    {
        IMetadataGatherer gatherer = new ImageGatherer();
        var properties = new Dictionary<string, object>();

        var result = await gatherer.GatherAsync(MetadataTarget.Text("example.png"), properties,
            new MetadataGatheringInput(), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(1920L, Assert.IsType<long>(properties["width"]));
        Assert.Equal("image/png", Assert.IsType<MediaPreviewArtifact>(properties["preview"]).ContentType);
    }

    private sealed class ImageGatherer : IMetadataGatherer
    {
        public string SourceId => "image";
        public string DisplayName => "Image";

        public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, object> properties,
            CancellationToken cancellationToken)
        {
            properties["width"] = 1920L;
            properties["preview"] = new MediaPreviewArtifact("image/png", new byte[] { 137, 80, 78, 71 });
            return Task.FromResult(MetadataGatheringResult.Success(SourceId));
        }
    }
}
