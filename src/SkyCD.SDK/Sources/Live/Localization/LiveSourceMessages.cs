using System.Diagnostics.CodeAnalysis;

namespace SkyCD.SDK.Sources.Live.Localization;

/// <summary>Provides remote catalog messages until the host installs its localized provider.</summary>
public static class LiveSourceMessages
{
    private static ILiveSourceMessageProvider provider = new DefaultLiveSourceMessageProvider();

    /// <summary>
    /// The provider used by the remote catalog exceptions. The host overwrites the default with a
    /// provider backed by its translation catalogs; assigning null restores the built-in English text.
    /// </summary>
    [AllowNull]
    public static ILiveSourceMessageProvider Provider
    {
        get => provider;
        set => provider = value ?? new DefaultLiveSourceMessageProvider();
    }

    internal static string Get(string key) => provider.Get(key);

    internal static string Format(string key, params object?[] arguments) => provider.Format(key, arguments);
}
