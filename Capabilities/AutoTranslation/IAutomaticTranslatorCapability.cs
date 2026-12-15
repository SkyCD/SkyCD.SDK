using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Configuration;

namespace SkyCD.SDK.Capabilities.AutoTranslation;

/// <summary>Provides one or more automatic translation methods from the same provider.</summary>
public interface IAutomaticTranslatorCapability : IPluginCapability
{
    /// <summary>The user-facing provider name.</summary>
    string Name { get; }

    /// <summary>Encoded PNG or monochrome SVG artwork, or an empty array when unavailable.</summary>
    byte[] Icon { get; }

    /// <summary>Supported methods with stable IDs unique within the provider.</summary>
    IReadOnlyList<AutomaticTranslationMethod> Methods { get; }

    /// <summary>Returns the supported method IDs ready to use with the supplied settings.</summary>
    IReadOnlyList<string> GetConfiguredMethodIds(IReadOnlyDictionary<string, string?> settings);

    /// <summary>Creates a configuration draft for a method, or returns null if the method has no fields.</summary>
    /// <remarks>The host owns the page lifetime and persists accepted settings.</remarks>
    Task<PluginConfigurationPage?> GetFormFieldsAsync(string methodId,
        IReadOnlyDictionary<string, string?> settings, CancellationToken cancellationToken = default);

    /// <summary>Translates text with the supplied method and settings. A null source language requests detection.</summary>
    Task<string> TranslateAsync(string methodId, IReadOnlyDictionary<string, string?> settings,
        string text, string? langFrom, string langTo, CancellationToken cancellationToken = default);
}
