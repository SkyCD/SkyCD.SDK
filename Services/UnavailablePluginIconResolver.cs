namespace SkyCD.SDK.Services;

/// <summary>The icon resolver used when the host does not render plugin artwork.</summary>
public sealed class UnavailablePluginIconResolver : IPluginIconResolver
{
    /// <summary>The shared headless resolver.</summary>
    public static IPluginIconResolver Instance { get; } = new UnavailablePluginIconResolver();

    private UnavailablePluginIconResolver()
    {
    }

    /// <inheritdoc />
    public object ResolveEmoji(string emoji) => throw new PluginIconResolutionException(emoji);

    /// <inheritdoc />
    public object ResolveImage(byte[] encodedImage) => throw new PluginIconResolutionException("encoded artwork");
}
