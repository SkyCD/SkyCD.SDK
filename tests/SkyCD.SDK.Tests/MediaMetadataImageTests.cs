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
        var input = new MetadataGatheringInput { FileName = "example.png" };

        Assert.True(gatherer.IsSupported(target, input, properties));

        var result = await gatherer.GatherAsync(target, properties, input, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(1920L, Assert.IsType<long>(properties["width"]));
        Assert.Equal("image/jpeg", Assert.IsType<MediaPreviewArtifact>(properties[KnownPropertyKeys.CoverImage]).ContentType);
        Assert.Equal("image/png", Assert.IsType<MediaPreviewArtifact>(properties[KnownPropertyKeys.Thumbnail]).ContentType);
    }

    private sealed class ImageGatherer : IMetadataGatherer
    {
        public string SourceId => "image";
        public string DisplayName => "Image";

        public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
            IDictionary<string, object> properties) =>
            properties.TryGetValue(KnownPropertyKeys.MimeType, out var contentType) && contentType is "image/png" &&
            properties.TryGetValue("Length", out var length) && length is long and > 0L;

        public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, object> properties,
            CancellationToken cancellationToken)
        {
            properties["width"] = 1920L;
            properties[KnownPropertyKeys.CoverImage] = new MediaPreviewArtifact("image/jpeg", new byte[] { 255, 216, 255 });
            properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact("image/png", new byte[] { 137, 80, 78, 71 });
            return Task.FromResult(MetadataGatheringResult.Success(SourceId));
        }
    }
}
