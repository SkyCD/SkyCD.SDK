namespace SkyCD.SDK.Capabilities;

/// <summary>
/// Declares the catalog property names whose values a plugin generates and that require
/// password protection in persisted catalogs. Use stable, globally unique property names.
/// </summary>
public interface IHasSecretProperties
{
    /// <summary>
    /// Gets the names of the protected properties.
    /// </summary>
    string[] SecretPropertiesNames { get; }
}
