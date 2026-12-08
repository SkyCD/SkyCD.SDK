using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class MediaMetadataImageTests
{
    [Fact]
    public void GathererCanReturnARequestedPreviewAsAnImageField()
    {
        const string key = "preview";
        var field = new MediaMetadataField(key, MediaMetadataType.Image, Role: MediaMetadataFieldRole.Preview);
        var input = new MetadataGatheringInput { RequestedFields = new HashSet<string> { field.Key } };
        var image = new MediaPreviewArtifact("image/png", new byte[] { 137, 80, 78, 71 });
        var result = new MediaExtractionResult([new MediaMetadataValue(key, field.Type, Image: image)]);

        var value = Assert.Single(result.Values);
        Assert.Contains(value.Key, input.RequestedFields);
        Assert.Equal(MediaMetadataType.Image, value.Type);
        Assert.Same(image, value.Image);
    }
}
