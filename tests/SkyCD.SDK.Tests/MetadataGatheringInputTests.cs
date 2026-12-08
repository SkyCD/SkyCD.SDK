using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class MetadataGatheringInputTests
{
    [Fact]
    public async Task WholeFileAndRangeHaveIndependentPositionsAndShareTheReadBudget()
    {
        var source = new TestSource([1, 2, 3, 4, 5]);
        var input = new MetadataGatheringInput { FileSource = source };
        using var whole = Assert.IsAssignableFrom<Stream>(input.OpenFileStream());
        using var range = Assert.IsAssignableFrom<Stream>(input.OpenFileStream(2, 10));

        Assert.Equal(5, whole.Length);
        Assert.Equal(3, range.Length);
        Assert.Equal(1, whole.ReadByte());
        Assert.Equal(1, range.Seek(-2, SeekOrigin.End));

        var buffer = new byte[4];
        Assert.Equal(2, await range.ReadAsync(buffer, CancellationToken.None));
        Assert.Equal(new byte[] { 4, 5 }, buffer[..2]);
        Assert.Equal(-1, range.ReadByte());
        Assert.Equal(1, whole.Position);
        Assert.Equal(2, source.RemainingReadBytes);
    }

    [Fact]
    public void InputWithoutFileDataHasNoStream()
    {
        var input = new MetadataGatheringInput();

        Assert.Null(input.OpenFileStream());
        Assert.Null(input.OpenFileStream(0, 1024));
    }

    private sealed class TestSource(byte[] bytes) : IMediaSource
    {
        public long Length => bytes.Length;
        public long RemainingReadBytes { get; private set; } = bytes.Length;

        public ValueTask<ReadOnlyMemory<byte>> ReadAsync(long offset, int count, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            RemainingReadBytes -= count;
            return ValueTask.FromResult<ReadOnlyMemory<byte>>(bytes.AsMemory((int)offset, count));
        }
    }
}
