using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>
/// Result payload for dynamic setup form fields, such as live-source creation forms.
/// </summary>
/// <remarks>Form values are display text bound by the host to the type's configuration model; they are not
/// plugin-local settings records.</remarks>
public sealed class PluginFormResult
{
    /// <summary>Gets whether the form completed successfully.</summary>
    public required bool Success { get; init; }

    /// <summary>Gets whether the form was dismissed without accepting changes.</summary>
    public bool Canceled { get; init; }

    /// <summary>Gets the accepted form field values keyed by field name; empty when canceled or failed.</summary>
    public IReadOnlyDictionary<string, string?> Values { get; init; } =
        new Dictionary<string, string?>(System.StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets an optional failure message.</summary>
    public string? Error { get; init; }
}
