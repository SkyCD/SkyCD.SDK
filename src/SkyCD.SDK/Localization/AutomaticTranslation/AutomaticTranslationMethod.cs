namespace SkyCD.SDK.Localization.AutomaticTranslation;

/// <summary>A provider's stable, local method identifier and its display name.</summary>
public sealed record AutomaticTranslationMethod(string Id, string Name)
{
    /// <summary>
    /// Encoded PNG or monochrome SVG artwork for this method. An empty array uses the provider's icon.
    /// </summary>
    public byte[] Icon { get; init; } = [];
}
