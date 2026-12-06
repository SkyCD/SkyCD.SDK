using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace SkyCD.SDK.Localization;

/// <summary>Serves per-language YAML translation catalogs embedded in a plugin assembly.</summary>
/// <remarks>
/// <para>
/// Each language lives in its own embedded <c>&lt;culture&gt;-&lt;group&gt;.yaml</c> document, so only the
/// requested catalog is read. The dash (not a dot) keeps the files as neutral main-assembly resources
/// instead of satellite assemblies. Unknown or unparseable cultures return null so the host falls back
/// to English, matching the per-culture contract on <see cref="ITranslationProvider"/>.
/// </para>
/// <para>
/// The host still owns namespacing and YAML parsing: this loader only reads the plugin's own embedded
/// documents, so nothing leaks into the global zone. The SDK package itself stays dependency-free.
/// </para>
/// </remarks>
public sealed class EmbeddedTranslationCatalog
{
    private readonly Assembly assembly;
    private readonly string resourcePrefix;
    private readonly SortedDictionary<string, string> cultures;

    public EmbeddedTranslationCatalog(Assembly assembly, string resourcePrefix)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        ArgumentException.ThrowIfNullOrWhiteSpace(resourcePrefix);
        this.assembly = assembly;
        this.resourcePrefix = resourcePrefix;
        cultures = AvailableCultures(assembly, resourcePrefix);
    }

    /// <summary>Cultures with an embedded catalog.</summary>
    public IReadOnlySet<string> GetSupportedCultures() =>
        new SortedSet<string>(cultures.Keys, StringComparer.OrdinalIgnoreCase);

    /// <summary>Returns the embedded YAML document for one BCP-47 culture, or null when unavailable.</summary>
    public string? GetCatalog(string cultureName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cultureName);
        string wanted;
        try
        {
            wanted = CultureInfo.GetCultureInfo(cultureName.Trim()).Name;
        }
        catch (CultureNotFoundException)
        {
            return null;
        }

        return cultures.TryGetValue(wanted, out var resourceName)
            ? ReadCatalog(wanted, resourceName)
            : null;
    }

    /// <summary>Returns culture names mapped to their embedded YAML documents.</summary>
    public IReadOnlyDictionary<string, string> GetTranslations()
    {
        var catalogs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var culture in cultures.Keys)
        {
            catalogs[culture] = GetCatalog(culture)
                ?? throw new EmbeddedTranslationCatalogException($"embedded catalog '{culture}' is missing");
        }

        return catalogs;
    }

    private static SortedDictionary<string, string> AvailableCultures(Assembly assembly, string resourcePrefix)
    {
        var cultures = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in assembly.GetManifestResourceNames())
        {
            if (!name.StartsWith(resourcePrefix, StringComparison.Ordinal)
                || !name.EndsWith(".yaml", StringComparison.Ordinal))
            {
                continue;
            }

            // The final dash separates the culture (including an optional region) from the catalog group.
            var fileName = name[resourcePrefix.Length..^".yaml".Length];
            var separator = fileName.LastIndexOf('-');
            var candidate = separator < 0 ? fileName : fileName[..separator];
            try
            {
                cultures[CultureInfo.GetCultureInfo(candidate).Name] = name;
            }
            catch (CultureNotFoundException)
            {
                // Not a culture catalog; leave it for its own owner.
            }
        }

        return cultures;
    }

    private string ReadCatalog(string cultureName, string resourceName)
    {
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new EmbeddedTranslationCatalogException($"embedded catalog '{cultureName}' is missing");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
