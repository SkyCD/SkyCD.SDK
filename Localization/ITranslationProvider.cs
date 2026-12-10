namespace SkyCD.SDK.Localization;

/// <summary>Resolves translation keys within a plugin namespace.</summary>
public interface ITranslationProvider
{
    /// <summary>Resolves a short key in the plugin's namespace using the active host language.</summary>
    /// <remarks>Returns the key when no translation is available.</remarks>
    string Get(string key) => key;

    /// <summary>Resolves and formats a short key using the active host language.</summary>
    string Format(string key, params object[] arguments) => Get(key);

    /// <summary>Culture used when a requested catalog is missing. Always English.</summary>
    const string FallbackCulture = "en";
}
