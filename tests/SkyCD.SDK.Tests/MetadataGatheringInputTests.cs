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
    public async Task RangeClampsReadsAndPreservesTheSharedPosition()
    {
        using var source = new MemoryStream([1, 2, 3, 4, 5], writable: false) { Position = 1 };
        var input = new MetadataGatheringInput { Stream = source };

        using (var range = Assert.IsAssignableFrom<Stream>(input.OpenFileStream(2, 10)))
        {
            Assert.Equal(3, range.Length);
            Assert.Equal(3, range.ReadByte());

            var buffer = new byte[4];
            Assert.Equal(2, await range.ReadAsync(buffer));
            Assert.Equal(new byte[] { 4, 5 }, buffer[..2]);
            Assert.Equal(-1, range.ReadByte());

            range.Seek(-1, SeekOrigin.End);
            Assert.Equal(5, range.ReadByte());
        }

        Assert.Equal(1, source.Position);
        Assert.Equal(2, source.ReadByte());
        Assert.Throws<ArgumentOutOfRangeException>(() => input.OpenFileStream(-1, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => input.OpenFileStream(2, -1));
    }

    [Fact]
    public void ForwardOnlyRangeReadsFromTheSharedPosition()
    {
        using var source = new ForwardOnlyStream([1, 2, 3, 4]);
        var input = new MetadataGatheringInput { Stream = source };

        Assert.Equal(1, source.ReadByte());
        using var range = Assert.IsAssignableFrom<Stream>(input.OpenFileStream(0, 2));
        Assert.False(range.CanSeek);
        Assert.Equal(2, range.ReadByte());
        Assert.Equal(3, range.ReadByte());
        Assert.Equal(-1, range.ReadByte());
        Assert.Equal(4, source.ReadByte());
        Assert.Throws<NotSupportedException>(() => input.OpenFileStream(1, 1));
    }

    [Fact]
    public void InputWithoutFileDataHasNoStream()
    {
        var input = new MetadataGatheringInput();

        Assert.Null(input.Stream);
        Assert.Null(input.OpenFileStream(0, 1024));
    }

    private sealed class ForwardOnlyStream(byte[] bytes) : MemoryStream(bytes, writable: false)
    {
        public override bool CanSeek => false;
    }
}
