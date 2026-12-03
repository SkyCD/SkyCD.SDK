namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>
/// Resolves the localized text used by remote catalog exceptions. The host replaces the default
/// provider with one backed by its translation catalogs before plugins run.
/// </summary>
public interface IRemoteCatalogMessageProvider
{
    /// <summary>Gets a template without arguments.</summary>
    /// <param name="key">One of the <see cref="RemoteCatalogMessageKeys"/> values.</param>
    /// <returns>The localized template, or the key when no translation is available.</returns>
    string Get(string key);

    /// <summary>Formats a template with positional arguments.</summary>
    /// <param name="key">One of the <see cref="RemoteCatalogMessageKeys"/> values.</param>
    /// <param name="arguments">Positional values referenced by <c>{0}</c>-style placeholders.</param>
    /// <returns>The formatted localized text, or the key when no translation is available.</returns>
    string Format(string key, params object?[] arguments);
}
