namespace SkyCD.SDK.Services;

/// <summary>
/// Desktop icon service, available through a public plugin capability constructor accepting
/// <see cref="IPluginIconResolver"/>. A headless host supplies <see cref="UnavailablePluginIconResolver.Instance"/>.
/// </summary>
/// <remarks>Each method returns an Avalonia <c>IImage</c> without an SDK dependency on Avalonia.</remarks>
public interface IPluginIconResolver
{
    /// <summary>Resolves an emoji from the desktop host's shared image pool.</summary>
    object ResolveEmoji(string emoji);

    /// <summary>Resolves encoded plugin artwork. Keep the byte array unchanged to reuse its cached image.</summary>
    object ResolveImage(byte[] encodedImage);
}
