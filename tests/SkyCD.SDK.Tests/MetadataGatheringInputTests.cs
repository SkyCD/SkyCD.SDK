using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class MetadataGatheringInputTests
{
    [Fact]
    public void StreamGetterReusesTheHostStreamAndItsPosition()
    {
        using var source = new MemoryStream([1, 2], writable: false);
        var input = new MetadataGatheringInput { Stream = source };

        var first = Assert.IsAssignableFrom<Stream>(input.Stream);
        Assert.Equal(1, first.ReadByte());
        Assert.Same(first, input.Stream);
        Assert.Equal(1, input.Stream.Position);
    }

    [Fact]
    public void RangeRequestsGoThroughTheHostFactory()
    {
        var input = new MetadataGatheringInput
        {
            FileRangeFactory = (offset, length) =>
            {
                Assert.Equal(2, offset);
                Assert.Equal(3, length);
                return new MemoryStream([3, 4, 5], writable: false);
            }
        };

        using var range = Assert.IsAssignableFrom<Stream>(input.OpenFileStream(2, 3));
        Assert.Equal(3, range.Length);
        Assert.Throws<ArgumentOutOfRangeException>(() => input.OpenFileStream(-1, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => input.OpenFileStream(2, -1));
    }

    [Fact]
    public void InputWithoutFileDataHasNoStream()
    {
        var input = new MetadataGatheringInput();

        Assert.Null(input.Stream);
        Assert.Null(input.OpenFileStream(0, 1024));
    }
}
