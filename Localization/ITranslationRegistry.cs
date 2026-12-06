namespace SkyCD.SDK.Localization;

/// <summary>Receives plugin translation catalogs from the host.</summary>
/// <remarks>
/// The host implements this registry and injects it into every discovered plugin that implements
/// <see cref="ITranslationRegistryConsumer"/>, scoped to that plugin's namespace. The host resolves
/// the requested culture, then its parent, then English. Plugins that predate this contract keep
/// serving <see cref="ITranslationProvider.GetTranslations"/> snapshots instead.
/// </remarks>
public interface ITranslationRegistry
{
    /// <summary>Registers one embedded translation catalog for the plugin being initialized.</summary>
    void RegisterCatalog(EmbeddedTranslationCatalog catalog);
}
