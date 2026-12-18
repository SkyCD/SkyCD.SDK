using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// Declares catalog properties that the host converts between their stored property graph and a
/// plugin-defined model type.
/// </summary>
/// <remarks>
/// <para>
/// Each entry maps a catalog property key, for example <c>skycd.example_model</c>, to a CLR model type.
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
public interface ICatalogPropertyModelProvider : IPluginCapability
{
    /// <summary>Gets the catalog property model types keyed by catalog property name.</summary>
    /// <remarks>Each property has at most one registered model type.</remarks>
    IDictionary<string, Type> PropertyModels { get; }
}
