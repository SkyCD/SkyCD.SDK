using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Names of plugin-owned text properties as they appear in catalog records.</summary>
public static class CatalogItemPropertyKey
{
    /// <summary>The reserved prefix for plugin-owned item properties.</summary>
    public const string Prefix = "skycd.plugin_";

    /// <summary>Gets the catalog record property key for a plugin ID and lower snake case name.</summary>
    public static string ForPlugin(string pluginId, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (!char.IsAsciiLetterLower(name[0]) ||
            name.Any(character => !char.IsAsciiLetterLower(character) && !char.IsAsciiDigit(character) && character != '_'))
        {
            throw new ArgumentException("Expected a lower snake case property name.", nameof(name));
        }

        return GetPluginPrefix(pluginId) + name;
    }

    /// <summary>Gets the prefix for all text properties owned by a plugin.</summary>
    public static string GetPluginPrefix(string pluginId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pluginId);
        var owner = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(pluginId.ToUpperInvariant())));
        return $"{Prefix}{owner}_";
    }
}
