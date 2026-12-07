using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace SkyCD.SDK.Localization;

/// <summary>Serves per-language YAML translation catalogs embedded in a plugin assembly.</summary>
/// <remarks>
/// <para>
/// Each language lives in its own embedded <c>&lt;culture&gt;.yaml</c> document under a single
/// plugin-owned folder (for example <c>Translations/en.yaml</c>), so only the requested catalog is
/// read. One package carries only its own domain: the assembly plus the resource prefix passed to the
/// constructor identify exactly whose translations are served. (The host app itself is the exception:
/// it ships several domains from shared <c>&lt;culture&gt;-&lt;group&gt;.yaml</c> documents and keeps
/// its own loader.) A plain <c>en.yaml</c> name keeps the file a neutral main-assembly resource instead
/// of a satellite assembly. Unknown or unparseable cultures return null so the host falls back to
/// English, matching the per-culture contract on <see cref="ITranslationProvider"/>.
/// </para>
/// <para>
/// The host still owns namespacing and YAML parsing: this loader only reads the plugin's own embedded
/// documents, so nothing leaks into the global zone. The SDK package itself stays dependency-free.
/// </para>
/// <para>
/// A plugin hands its instance to the injected host <see cref="ITranslationRegistry"/> through
/// <see cref="ITranslationRegistryConsumer"/> instead of forwarding each contract member, so the host
/// always talks to this implementation directly.
/// </para>
/// </remarks>
public sealed class EmbeddedTranslationCatalog : ITranslationProvider
{
    private readonly Assembly assembly;
    private readonly string resourcePrefix;

    /// <summary>Creates a catalog that reads translation resources with the given prefix from an assembly.</summary>
    public EmbeddedTranslationCatalog(Assembly assembly, string resourcePrefix)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        ArgumentException.ThrowIfNullOrWhiteSpace(resourcePrefix);
        this.assembly = assembly;
        this.resourcePrefix = resourcePrefix;
    }

    /// <summary>Cultures with an embedded catalog.</summary>
    public IReadOnlySet<string> GetSupportedCultures()
    {
        var cultures = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in assembly.GetManifestResourceNames())
        {
            if (!name.StartsWith(resourcePrefix, StringComparison.Ordinal)
                || !name.EndsWith(".yaml", StringComparison.Ordinal))
            {
                continue;
            }

            var candidate = name[resourcePrefix.Length..^".yaml".Length];
            try
            {
                cultures.Add(CultureInfo.GetCultureInfo(candidate).Name);
            }
            catch (CultureNotFoundException)
            {
                // Not a culture catalog; leave it for its own owner.
            }
        }

        return cultures;
    }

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

        using var stream = assembly.GetManifestResourceStream(resourcePrefix + wanted + ".yaml");
        if (stream is null)
        {
            return null;
        }

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>Returns culture names mapped to their embedded YAML documents.</summary>
    public IReadOnlyDictionary<string, string> GetTranslations()
    {
        var catalogs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var culture in GetSupportedCultures())
        {
            catalogs[culture] = GetCatalog(culture)
                ?? throw new EmbeddedTranslationCatalogException($"embedded catalog '{culture}' is missing");
        }

        return catalogs;
    }
}
