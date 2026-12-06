namespace SkyCD.SDK.Localization;

/// <summary>Exposes a plugin's embedded translation catalog directly to the host.</summary>
/// <remarks>
/// A plugin implements this instead of forwarding each <see cref="ITranslationProvider"/> member: the
/// host reads <see cref="TranslationCatalog"/> once and calls it directly, so per-plugin forwarding
/// methods are unnecessary. <see cref="ITranslationProvider.GetTranslations"/> is still implemented for
/// hosts that predate this contract.
/// </remarks>
public interface IEmbeddedTranslationCatalogSource
{
    /// <summary>The plugin's own embedded translation catalog.</summary>
    EmbeddedTranslationCatalog TranslationCatalog { get; }
}
