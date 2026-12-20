using SkyCD.SDK.Models;

namespace SkyCD.SDK.Collections;

/// <summary>Queryable access to the owning plugin's single settings record.</summary>
/// <remarks>The collection always exposes one record, identified by the owning plugin ID. Adding a record
/// replaces the current settings; removing or clearing the record restores the default settings. The inherited
/// <see cref="IQueryableCollection{T}.Changed"/> event provides a detached snapshot of the newly persisted settings.</remarks>
/// <typeparam name="TSettings">The plugin-defined settings model.</typeparam>
public interface IPluginSettingsCollection<TSettings> : IQueryableCollection<TSettings>
    where TSettings : class, IModel, new()
{
    /// <summary>Gets the persisted settings, or a default instance when none have been saved.</summary>
    TSettings Get();

    /// <summary>Persists the supplied settings as the plugin's current record.</summary>
    void Save(TSettings settings);
}
