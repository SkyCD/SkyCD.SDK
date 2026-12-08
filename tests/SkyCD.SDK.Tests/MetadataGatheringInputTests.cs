using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class MetadataGatheringInputTests
{
    [Theory]
    [InlineData("image.PNG", "png")]
    [InlineData("archive.tar.gz", "gz")]
    [InlineData("README", "")]
    [InlineData(null, null)]
    public void FileExtensionIsDerivedFromTheName(string? fileName, string? expected)
    {
        var input = new MetadataGatheringInput { FileName = fileName };

        Assert.Equal(expected, input.FileExtension);
    }

    [Fact]
    public void StreamConstructorUsesTheSuppliedInstanceAndPosition()
    {
        using var source = new MemoryStream([1, 2], writable: false) { Position = 1 };
        var input = new MetadataGatheringInput(source);

        Assert.Same(source, input.Stream);
        Assert.Equal(2, input.Stream.ReadByte());
    }

    [Fact]
    public void StreamGetterOpensOnceAndPreservesPosition()
    {
        using var source = new MemoryStream([1, 2], writable: false);
        var input = new FileInput(source);

        Assert.Equal(0, input.OpenCount);
        var first = Assert.IsAssignableFrom<Stream>(input.Stream);
        Assert.Equal(1, first.ReadByte());
        Assert.Same(first, input.Stream);
        Assert.Equal(1, input.Stream.Position);
        Assert.Equal(1, input.OpenCount);
    }

    [Fact]
    public async Task RangeClampsReadsAndPreservesTheSharedPosition()
    {
        using var source = new MemoryStream([1, 2, 3, 4, 5], writable: false) { Position = 1 };
        var input = new FileInput(source);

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
        var input = new FileInput(source);

        Assert.Equal(1, source.ReadByte());
        using var range = Assert.IsAssignableFrom<Stream>(input.OpenFileStream(0, 2));
        Assert.False(range.CanSeek);
        Assert.Equal(2, range.ReadByte());
        Assert.Equal(3, range.ReadByte());
        Assert.Equal(-1, range.ReadByte());
        Assert.Equal(4, source.ReadByte());
        Assert.Throws<ForwardOnlyFileRangeException>(() => input.OpenFileStream(1, 1));
    }

    [Fact]
    public void InputWithoutFileDataThrowsOnAccess()
    {
        var input = new MetadataGatheringInput();

        Assert.Throws<MetadataInputStreamUnavailableException>(() => _ = input.Stream);
        Assert.Throws<MetadataInputStreamUnavailableException>(() => input.OpenFileStream(0, 1024));
    }

    [Fact]
    public void OpeningARangePropagatesTheOpenFailure()
    {
        var failure = new IOException("Unable to read the file.");
        var input = new UnreadableFileInput(failure);

        Assert.Same(failure, Assert.Throws<IOException>(() => input.OpenFileStream(0, 1024)));
        Assert.Same(failure, Assert.Throws<IOException>(() => _ = input.Stream));
    }

    private sealed class FileInput(Stream source) : MetadataGatheringInput
    {
        public int OpenCount { get; private set; }

        protected override Stream OpenStream()
        {
            OpenCount++;
            return source;
        }
    }

    private sealed class UnreadableFileInput(IOException failure) : MetadataGatheringInput
    {
        protected override Stream OpenStream() => throw failure;
    }

    private sealed class ForwardOnlyStream(byte[] bytes) : MemoryStream(bytes, writable: false)
    {
        public override bool CanSeek => false;
    }
}
