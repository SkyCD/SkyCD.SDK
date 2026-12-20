using System;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Collections;

/// <summary>Queryable access to the owning plugin's single settings record.</summary>
/// <remarks>The collection always exposes one record, identified by the owning plugin ID. Adding a record
/// replaces the current settings; removing or clearing the record restores the default settings.</remarks>
/// <typeparam name="TSettings">The plugin-defined settings model.</typeparam>
public interface IPluginSettingsCollection<TSettings> : ICatalogQueryableCollection<TSettings>
    where TSettings : class, IModel, new()
{
    /// <summary>Occurs after the owning plugin's persisted settings change successfully.</summary>
    /// <remarks>All handles for the same plugin's settings record receive notifications, including changes made
    /// through another configuration page or a reset to defaults. Each notification supplies a snapshot of the
    /// committed settings. Editing an unsaved model or saving equivalent settings does not raise this event.
    /// Handlers run after persistence has succeeded and cannot roll back that save.</remarks>
    event EventHandler<TSettings>? SettingsChanged;

    /// <summary>Gets the persisted settings, or a default instance when none have been saved.</summary>
    TSettings Get();

    /// <summary>Persists the supplied settings as the plugin's current record.</summary>
    void Save(TSettings settings);
}
