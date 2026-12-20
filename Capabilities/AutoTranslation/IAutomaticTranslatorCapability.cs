using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.AutoTranslation;

/// <summary>Provides one or more automatic translation methods from the same provider.</summary>
/// <remarks>
/// Providers can contribute Options pages through <c>IPluginConfigurationCapability</c> and subscribe to persisted
/// settings changes through <c>IPluginSettingsCollection&lt;TSettings&gt;.SettingsChanged</c>.
/// </remarks>
public interface IAutomaticTranslatorCapability : IPluginCapability
{
    /// <summary>The user-facing provider name.</summary>
    string Name { get; }

    /// <summary>Encoded PNG or monochrome SVG artwork, or an empty array when unavailable.</summary>
    byte[] Icon { get; }

    /// <summary>Supported methods with stable IDs unique within the provider.</summary>
    IReadOnlyList<AutomaticTranslationMethod> Methods { get; }

    /// <summary>Returns the supported method IDs ready to use with the provider’s current configuration.</summary>
    IReadOnlyList<string> ConfiguredMethodIds { get; }

    /// <summary>Translates text using the supplied method and the provider’s current configuration. A null source language requests detection.</summary>
    Task<string> TranslateAsync(string methodId, string text, string? langFrom, string langTo, CancellationToken cancellationToken = default);
}
