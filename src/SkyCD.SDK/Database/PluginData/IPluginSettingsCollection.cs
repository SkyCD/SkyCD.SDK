using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.PluginData;

/// <summary>Queryable access to the owning plugin's single settings record.</summary>
/// <remarks>The collection always exposes one record using the model's stable ID. The backing store is scoped to the
/// owning plugin ID. Adding a record replaces the current settings; removing or clearing the record restores the default settings. The inherited
/// <see cref="IQueryableCollection{T,TId}.Changed"/> event provides a detached snapshot of the newly persisted settings.
/// A transaction started through this collection uses the owning plugin database service's scope.</remarks>
/// <typeparam name="TSettings">The plugin-defined settings model.</typeparam>
/// <typeparam name="TId">The settings model identifier type.</typeparam>
public interface IPluginSettingsCollection<TSettings, TId> : IQueryableCollection<TSettings, TId>, ITransactionalDatabase
    where TSettings : class, IModel<TId>, new()
    where TId : notnull
{
    /// <summary>Gets the persisted settings, or a default instance when none have been saved.</summary>
    TSettings Get();

    /// <summary>Persists the supplied settings as the plugin's current record.</summary>
    void Save(TSettings settings);
}
