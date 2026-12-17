using SkyCD.SDK.Services.Exceptions;

namespace SkyCD.SDK.Services;

/// <summary>
/// Desktop icon service, available through a public plugin capability constructor accepting
/// <see cref="IPluginIconResolver"/>. Headless hosts can report unavailable artwork with <see cref="PluginIconResolutionException"/>.
/// </summary>
/// <remarks>Each method returns an Avalonia <c>IImage</c> without an SDK dependency on Avalonia.</remarks>
public interface IPluginIconResolver
{
    /// <summary>Resolves an emoji from the desktop host's shared image pool.</summary>
    object ResolveEmoji(string emoji);

    /// <summary>Resolves encoded plugin artwork. Keep the byte array unchanged to reuse its cached image.</summary>
    object ResolveImage(byte[] encodedImage);

    /// <summary>Resolves the embedded <c>SkyCD.Plugin.Icon.ico</c> in the assembly containing <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">A type declared in the plugin assembly that owns the icon.</typeparam>
    /// <exception cref="PluginIconResolutionException">The host cannot resolve the plugin icon.</exception>
    object ResolvePluginIcon<T>() =>
        throw new PluginIconResolutionException(typeof(T).Assembly.GetName().Name ?? typeof(T).Name);
}
