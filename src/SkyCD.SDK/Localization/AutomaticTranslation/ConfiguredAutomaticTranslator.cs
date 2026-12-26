namespace SkyCD.SDK.Localization.AutomaticTranslation;

/// <summary>An available, configured automatic translator.</summary>
/// <param name="Id">The host-assigned service identifier used to route requests.</param>
/// <param name="Name">The user-facing name of this configuration.</param>
/// <param name="ProviderName">The user-facing name of the provider.</param>
/// <param name="Icon">
/// Encoded PNG or monochrome SVG display artwork. The host uses the method's icon when supplied,
/// otherwise it uses the provider's icon. An empty array indicates that neither supplies an icon.
/// </param>
public sealed record ConfiguredAutomaticTranslator(string Id, string Name, string ProviderName, byte[] Icon);
