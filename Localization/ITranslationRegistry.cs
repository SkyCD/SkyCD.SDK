namespace SkyCD.SDK.Localization;

/// <summary>Registers embedded catalogs and resolves translation keys within a plugin namespace.</summary>
/// <remarks>
/// The host supplies a plugin-scoped registry to discovered capability constructors that
/// request this service. Register catalogs during construction. The host activates the
/// collected catalogs after discovery and resolves lookups using the active culture,
/// its parent, and English.
/// </remarks>
public interface ITranslationRegistry : ITranslationProvider
{
    /// <summary>Registers one embedded translation catalog for the capability being constructed.</summary>
    void RegisterCatalog(EmbeddedTranslationCatalog catalog);
}
