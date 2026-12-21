using SkyCD.SDK.Database.Catalog.Processing.Metadata.Gathering;
using SkyCD.SDK.Database.Catalog.Properties;
using Xunit;

namespace SkyCD.SDK.Tests.Database.Catalog.Processing.Metadata.Gathering;

public sealed class MediaMetadataImageTests
{
    [Fact]
    public async Task GathererWritesCoverAndThumbnailIndependently()
    {
        IMetadataGathererCapability gatherer = new ImageGatherer();
        var properties = new Dictionary<string, object> { [KnownPropertyKeys.MimeType] = "image/png", ["Length"] = 4L };
        var input = new MetadataGatheringInput { FileName = "example.png", MimeType = "image/png" };

        Assert.True(gatherer.IsSupported(input));

        var result = await gatherer.GatherAsync(input, properties, CancellationToken.None);

        Assert.False(result.Skipped);
        Assert.Equal(1920L, Assert.IsType<long>(properties["width"]));
        Assert.Equal(new byte[] { 255, 216, 255 }, Assert.IsType<byte[]>(properties[KnownPropertyKeys.CoverImage]));
        Assert.Equal(new byte[] { 137, 80, 78, 71 }, Assert.IsType<byte[]>(properties[KnownPropertyKeys.Thumbnail]));
    }

    private sealed class ImageGatherer : IMetadataGathererCapability
    {
        public string SourceId => "image";
        public string DisplayName => "Image";

        public bool IsSupported(MetadataGatheringInput input) => input.MimeType is "image/png";

        public Task<MetadataGatheringResult> GatherAsync(MetadataGatheringInput input, IDictionary<string, object> properties,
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
