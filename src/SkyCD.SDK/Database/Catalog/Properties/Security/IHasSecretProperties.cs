namespace SkyCD.SDK.Database.Catalog.Properties.Security;

/// <summary>
/// Declares the catalog property names whose values a plugin generates and that require
/// password protection in persisted catalogs. Use stable, globally unique property names.
/// </summary>
public interface IHasSecretProperties
{
    /// <summary>
    /// Gets the names of protected properties. Use dotted paths for fields of an object property.
    /// For a live source model, prefix the configuration field path with the live-source configuration property key.
    /// </summary>
    string[] SecretPropertiesNames { get; }
}
