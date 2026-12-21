namespace SkyCD.SDK.Localization.AutomaticTranslation;

/// <summary>An available, configured automatic translator.</summary>
/// <param name="Id">The host-assigned service identifier used to route requests.</param>
/// <param name="Name">The user-facing name of this configuration.</param>
/// <param name="ProviderName">The user-facing name of the provider.</param>
/// <param name="Method">The selected provider method.</param>
/// <param name="Icon">Encoded PNG or monochrome SVG artwork, or an empty array.</param>
public sealed record ConfiguredAutomaticTranslator(string Id, string Name, string ProviderName,
    AutomaticTranslationMethod Method, byte[] Icon);
