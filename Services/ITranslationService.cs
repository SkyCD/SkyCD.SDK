using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.AutoTranslation;

using SkyCD.SDK.Localization;

namespace SkyCD.SDK.Services;

/// <summary>Registers and resolves plugin-local catalogs and routes automatic translation requests.</summary>
public interface ITranslationService
{
    /// <summary>Culture used when no catalog is available for the requested culture.</summary>
    const string FallbackCulture = "en";

    /// <summary>Resolves a key in the plugin's namespace and returns the key if no translation exists.</summary>
    string Get(string key) => key;

    /// <summary>Resolves and formats a key in the plugin's namespace.</summary>
    string Format(string key, params object[] arguments) => Get(key);

    /// <summary>Registers a plugin's embedded catalog during capability construction.</summary>
    void RegisterCatalog(EmbeddedTranslationCatalog catalog);

    /// <summary>Gets the automatic translators currently configured and available in the host.</summary>
    IReadOnlyList<ConfiguredAutomaticTranslator> ConfiguredAutomaticTranslators { get; }

    /// <summary>Translates text using the selected service and automatic source language detection.</summary>
    Task<string> DoAutomaticTranslatationAsync(string serviceId, string text, string langTo,
        CancellationToken cancellationToken = default) =>
        DoAutomaticTranslatationAsync(serviceId, text, null, langTo, cancellationToken);

    /// <summary>Translates text using the configured service. A null source language requests detection.</summary>
    Task<string> DoAutomaticTranslatationAsync(string serviceId, string text, string? langFrom, string langTo,
        CancellationToken cancellationToken = default);
}
