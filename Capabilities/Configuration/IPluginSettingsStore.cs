namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>Reads and updates the calling plugin's application-scoped settings.</summary>
public interface IPluginSettingsStore
{
    /// <summary>Reads a saved setting. An existing setting can contain a null value.</summary>
    bool TryGetValue(string key, out string? value);

    /// <summary>Saves a setting while retaining the other settings in the store.</summary>
    void SetValue(string key, string? value);
}
