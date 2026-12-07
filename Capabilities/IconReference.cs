using System;

namespace SkyCD.SDK.Capabilities;

/// <summary>Describes artwork to resolve in the host without loading a UI framework in the plugin.</summary>
public sealed class IconReference
{
    private IconReference(string? emoji, ReadOnlyMemory<byte> encodedImage)
    {
        Emoji = emoji;
        EncodedImage = encodedImage;
    }

    /// <summary>The emoji to resolve, if the reference describes an emoji.</summary>
    public string? Emoji { get; }

    /// <summary>The encoded image bytes, if the plugin supplies its own artwork.</summary>
    public ReadOnlyMemory<byte> EncodedImage { get; }

    /// <summary>Creates a reference to an emoji. The host chooses how to render it and may display a fallback.</summary>
    /// <param name="emoji">The Unicode emoji sequence.</param>
    public static IconReference FromEmoji(string emoji)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(emoji);
        return new IconReference(emoji, default);
    }

    /// <summary>Creates a reference to an encoded image, such as a PNG or ICO.</summary>
    /// <param name="image">The encoded image bytes. The plugin must keep them unchanged.</param>
    public static IconReference FromEncodedImage(ReadOnlyMemory<byte> image)
    {
        ArgumentOutOfRangeException.ThrowIfZero(image.Length, nameof(image));
        return new IconReference(null, image);
    }
}
