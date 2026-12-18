namespace SkyCD.SDK.Capabilities;

/// <summary>
/// Declares the catalog property names whose values a plugin generates and that require
/// password protection in persisted catalogs. Use stable, globally unique property names.
/// </summary>
public interface IHasSecretProperties
{
    /// <summary>
    /// Gets the names of protected properties. Use dotted paths for fields of an object property.
    /// A live source may declare configuration field names and relative paths inside its configuration model.
    /// </summary>
    string[] SecretPropertiesNames { get; }
}
