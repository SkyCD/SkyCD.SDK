using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Localization;

/// <summary>Supplies translation catalogs or resolves keys when injected by the host.</summary>
public interface ITranslationProvider
{
    /// <summary>Resolves a short key in the plugin's namespace using the active host language.</summary>
    /// <remarks>Returns the key when no translation is available. Catalog-only providers return the key.</remarks>
    string Get(string key) => key;

    /// <summary>Resolves and formats a short key using the active host language.</summary>
    /// <remarks>Catalog-only providers return the key.</remarks>
    string Format(string key, params object[] arguments) => Get(key);

    /// <summary>Culture used when a requested catalog is missing. Always English.</summary>
    const string FallbackCulture = "en";

    /// <summary>Returns culture names mapped to flat YAML key/value documents.</summary>
    IReadOnlyDictionary<string, string> GetTranslations();

    /// <summary>Culture names this provider can supply. Defaults to the eager snapshot keys.</summary>
    IReadOnlySet<string> GetSupportedCultures() =>
        new HashSet<string>(GetTranslations().Keys, StringComparer.OrdinalIgnoreCase);

    /// <summary>Returns the flat YAML document for one BCP-47 culture, or null when unavailable.</summary>
    /// <remarks>
    /// The default implementation reads the eager snapshot. Providers with embedded per-language
    /// resources override this to load only the requested document.
    /// </remarks>
    string? GetCatalog(string cultureName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cultureName);
        return GetTranslations().TryGetValue(cultureName, out var yaml) ? yaml : null;
    }
}
