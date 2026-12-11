using SkyCD.SDK.Capabilities.Media;
using SkyCD.SDK.Capabilities.Properties;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class MediaMetadataImageTests
{
    [Fact]
    public async Task GathererWritesCoverAndThumbnailIndependently()
    {
        IMetadataGatherer gatherer = new ImageGatherer();
        var properties = new Dictionary<string, object> { [KnownPropertyKeys.MimeType] = "image/png", ["Length"] = 4L };
        var target = MetadataTarget.Text("example.png");
        var input = new MetadataGatheringInput { FileName = "example.png", MimeType = "image/png" };

        Assert.True(gatherer.IsSupported(input));

        var result = await gatherer.GatherAsync(target, properties, input, CancellationToken.None);

        Assert.False(result.Skipped);
        Assert.Equal(1920L, Assert.IsType<long>(properties["width"]));
        Assert.Equal(new byte[] { 255, 216, 255 }, Assert.IsType<byte[]>(properties[KnownPropertyKeys.CoverImage]));
        Assert.Equal(new byte[] { 137, 80, 78, 71 }, Assert.IsType<byte[]>(properties[KnownPropertyKeys.Thumbnail]));
    }

    private sealed class ImageGatherer : IMetadataGatherer
    {
        public string SourceId => "image";
        public string DisplayName => "Image";

        public bool IsSupported(MetadataGatheringInput input) => input.MimeType is "image/png";

        public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, object> properties,
            CancellationToken cancellationToken)
        {
            Assert.Equal(4L, properties["Length"]);
            properties["width"] = 1920L;
            properties[KnownPropertyKeys.CoverImage] = new byte[] { 255, 216, 255 };
            properties[KnownPropertyKeys.Thumbnail] = new byte[] { 137, 80, 78, 71 };
            return Task.FromResult(MetadataGatheringResult.Success(SourceId));
        }
    }
}
