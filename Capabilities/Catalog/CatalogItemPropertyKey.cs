using System;
using System.Linq;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Names of shared text properties as they appear in catalog records.</summary>
public static class CatalogItemPropertyKey
{
    /// <summary>The reserved prefix for shared item properties.</summary>
    public const string Prefix = "skycd.plugin_";

    /// <summary>Gets the catalog record property key for a lower snake case name shared by all plugins.</summary>
    public static string ForName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (!char.IsAsciiLetterLower(name[0]) ||
            name.Any(character => !char.IsAsciiLetterLower(character) && !char.IsAsciiDigit(character) && character != '_'))
        {
            throw new ArgumentException("Expected a lower snake case property name.", nameof(name));
        }

        return Prefix + name;
    }
}
