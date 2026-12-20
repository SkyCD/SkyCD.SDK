namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>Reports whether a configuration page can be committed.</summary>
public sealed class PluginConfigurationValidationResult
{
    /// <summary>Gets whether the draft passed validation.</summary>
    public required bool IsValid { get; init; }

    /// <summary>Gets the message shown to the user when validation fails.</summary>
    public string? Error { get; init; }
}
