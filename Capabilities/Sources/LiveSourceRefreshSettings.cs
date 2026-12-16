using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Reads the automatic-refresh preference of a registered Internet source folder.</summary>
public static class LiveSourceRefreshSettings
{
    /// <summary>The catalog property that opts a folder in to periodic refresh.</summary>
    public const string AutomaticRefreshProperty = "skycd.remote_sync_enabled";

    /// <summary>Returns true if the folder has enabled automatic refresh.</summary>
    public static bool IsEnabled(IReadOnlyDictionary<string, object?> properties) =>
        properties.GetValueOrDefault(AutomaticRefreshProperty) switch
        {
            true => true,
            string value when bool.TryParse(value, out var enabled) => enabled,
            _ => false
        };
}
