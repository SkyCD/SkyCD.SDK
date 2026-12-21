using System;
using System.Collections.Generic;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.Database.Catalog.Properties;

/// <summary>
/// Declares catalog and item properties that the host converts between their stored property graph
/// and a plugin-defined model type.
/// </summary>
/// <remarks>
/// <para>
/// Each entry maps a property key, for example <c>skycd.example_model</c>, to a CLR model type.
/// Item and catalog levels are registered separately because the same key may have different meanings
/// and models at each level.
/// The model type must have a public parameterless constructor and be serializable with the host's default
/// JSON conventions (camel-case member names). It may optionally declare the read hook
/// <c>public static bool TryParse(object? stored, out TModel model)</c>. The host calls the hook first with
/// the stored property graph; when it returns false or is absent, standard deserialization is used, and when
/// both fail the original stored value is preserved unchanged. The hook must always assign a non-null
/// instance to <c>model</c>, filled with default values when parsing fails.
/// </para>
/// <para>
/// Registrations only apply while the providing plugin is loaded and enabled. Stored values for keys
/// with no active provider are left untouched, so catalogs stay lossless when a plugin is disabled,
/// absent or uninstalled.
/// </para>
/// </remarks>
public interface ICatalogPropertyModelProviderCapability : IPluginCapability
{
    /// <summary>Gets the entry property model types keyed by entry property name.</summary>
    /// <remarks>Each property has at most one registered model type.</remarks>
    IDictionary<string, Type> ItemPropertyModels { get; }

    /// <summary>Gets the catalog property model types keyed by catalog property name.</summary>
    /// <remarks>Each property has at most one registered model type.</remarks>
    IDictionary<string, Type> CatalogPropertyModels { get; }
}
