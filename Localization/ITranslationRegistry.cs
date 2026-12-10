namespace SkyCD.SDK.Localization;

/// <summary>Lets plugins register translation catalogs with the host.</summary>
/// <remarks>
/// The host passes this registry to each discovered capability that implements
/// <see cref="ITranslationRegistryConsumer"/>, scoped to that plugin's namespace. The host resolves
/// the requested culture, then its parent, then English.
/// </remarks>
public interface ITranslationRegistry
{
    /// <summary>Registers one embedded translation catalog for the plugin being initialized.</summary>
    void RegisterCatalog(EmbeddedTranslationCatalog catalog);
}
