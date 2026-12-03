using System.Diagnostics.CodeAnalysis;

namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>Provides remote catalog messages until the host installs its localized provider.</summary>
public static class RemoteCatalogMessages
{
    private static IRemoteCatalogMessageProvider provider = new DefaultRemoteCatalogMessageProvider();

    /// <summary>
    /// The provider used by the remote catalog exceptions. The host overwrites the default with a
    /// provider backed by its translation catalogs; assigning null restores the built-in English text.
    /// </summary>
    [AllowNull]
    public static IRemoteCatalogMessageProvider Provider
    {
        get => provider;
        set => provider = value ?? new DefaultRemoteCatalogMessageProvider();
    }

    internal static string Get(string key) => provider.Get(key);

    internal static string Format(string key, params object?[] arguments) => provider.Format(key, arguments);
}
