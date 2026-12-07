using System;
using SkyCD.SDK.Capabilities;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class IconReferenceTests
{
    [Fact]
    public void EmojiReferencePreservesEmojiSequence()
    {
        var icon = IconReference.FromEmoji("🛡️");

        Assert.Equal("🛡️", icon.Emoji);
        Assert.True(icon.EncodedImage.IsEmpty);
    }

    [Fact]
    public void EncodedReferencePreservesArtwork()
    {
        byte[] artwork = [1, 2, 3];
        var icon = IconReference.FromEncodedImage(artwork);

        Assert.Null(icon.Emoji);
        Assert.Equal(artwork, icon.EncodedImage.ToArray());
    }

    [Fact]
    public void FactoriesRejectEmptyReferences()
    {
        Assert.Throws<ArgumentException>(() => IconReference.FromEmoji(" "));
        Assert.Throws<ArgumentOutOfRangeException>(() => IconReference.FromEncodedImage(default));
    }
}
