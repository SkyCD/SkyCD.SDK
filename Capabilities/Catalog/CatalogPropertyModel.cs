using System;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Registers a model type that represents one catalog property value.</summary>
/// <remarks>
/// <para>
/// The host stores the property as a plain property graph of nested dictionaries, lists, primitives and nulls.
/// It converts that graph to <see cref="ModelType"/> when properties are read and serializes the model back to
/// the same graph shape when properties are saved or exported.
/// </para>
/// <para>
/// <see cref="ModelType"/> must have a public parameterless constructor and be serializable with the host's
/// default JSON conventions (camel-case member names). A model type may optionally declare the read hook
/// <c>public static bool TryParse(object? stored, out TModel model)</c>. The host calls the hook first with
/// the stored property graph; when it returns false or is absent, standard deserialization is used, and when
/// both fail the original stored value is preserved unchanged. The hook must always assign a non-null
/// instance to <c>model</c>, filled with default values when parsing fails.
/// </para>
/// <para>
/// Writing always uses standard serialization. Fields present in the stored dictionary that the model does
/// not declare are preserved on write. Properties without a registered model, or whose stored value cannot be
/// converted, are kept exactly as stored.
/// </para>
/// </remarks>
/// <param name="PropertyName">The catalog property key, for example <c>skycd.item_location</c>.</param>
/// <param name="ModelType">The CLR model type for the property value.</param>
public sealed record CatalogPropertyModel(string PropertyName, Type ModelType);
