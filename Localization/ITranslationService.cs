using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.AutoTranslation;

namespace SkyCD.SDK.Localization;

/// <summary>Registers and resolves plugin-local catalogs and routes automatic translation requests.</summary>
public interface ITranslationService : ITranslationRegistry
{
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
