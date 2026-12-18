namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>
/// Typed access to the owning plugin's record in the shared main plugin table. The table is shared by all
/// plugins, but the host scopes access so a plugin only reads and writes its own settings.
/// </summary>
/// <typeparam name="TSettings">The plugin-defined settings model.</typeparam>
public interface IPluginSettingsRepository<TSettings>
    where TSettings : class, new()
{
    /// <summary>Gets the persisted settings, or a default instance when none have been saved.</summary>
    TSettings Get();

    /// <summary>Persists the supplied settings as the plugin's current record.</summary>
    void Save(TSettings settings);
}
