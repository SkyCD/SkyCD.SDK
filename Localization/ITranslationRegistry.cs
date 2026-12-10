namespace SkyCD.SDK.Localization;

/// <summary>Lets plugins register translation catalogs with the host.</summary>
/// <remarks>
/// The host supplies a plugin-scoped registry to discovered capability constructors that
/// request this service. Register catalogs during construction. The host resolves the
/// requested culture, then its parent, then English.
/// </remarks>
public interface ITranslationRegistry
{
    /// <summary>Registers one embedded translation catalog for the capability being constructed.</summary>
    void RegisterCatalog(EmbeddedTranslationCatalog catalog);
}
