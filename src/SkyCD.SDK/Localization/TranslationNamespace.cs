using System;

namespace SkyCD.SDK.Localization;

/// <summary>Derives a plugin translation domain from its assembly name.</summary>
/// <remarks>
/// Translation catalogs are namespaced by domain (for example
/// <c>plugins.metadata.opensubtitles</c>), not by the persisted plugin ID, so display names stay stable
/// even when plugin IDs carry legacy vendor segments. Assemblies built with the standard
/// <c>SkyCD.Plugin.&lt;Kind&gt;.&lt;Subject&gt;</c> name map to <c>plugins.&lt;kind&gt;.&lt;subject&gt;</c>;
/// anything else falls back to the plugin ID, preserving the previous behavior.
/// </remarks>
public static class TranslationNamespace
{
    private const string AssemblyPrefix = "SkyCD.Plugin.";
    private const string DomainPrefix = "plugins.";

    /// <summary>Returns the translation domain for a plugin assembly, or the legacy ID-based domain.</summary>
    public static string FromAssemblyName(string? assemblyName, string pluginId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pluginId);
        if (!string.IsNullOrWhiteSpace(assemblyName) &&
            assemblyName.StartsWith(AssemblyPrefix, StringComparison.Ordinal) &&
            assemblyName.Length > AssemblyPrefix.Length)
        {
            return DomainPrefix + assemblyName[AssemblyPrefix.Length..].ToLowerInvariant();
        }

        return DomainPrefix + pluginId;
    }
}
