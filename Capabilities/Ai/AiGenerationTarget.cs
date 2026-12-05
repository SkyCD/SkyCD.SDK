using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Ai;

/// <summary>A configured model or agent and the media types supported by its adapter.</summary>
/// <param name="Id">Stable provider-local ID, qualified by the host when returned to consumers.</param>
/// <param name="DisplayName">User-facing model or agent name.</param>
/// <param name="ProcessingDestination">User-facing description of where inputs are processed.</param>
/// <param name="InputMediaTypes">Supported input MIME types or subtype wildcards such as image/*.</param>
/// <param name="OutputMediaTypes">Supported output MIME types or subtype wildcards such as audio/*.</param>
public sealed record AiGenerationTarget(
    string Id,
    string DisplayName,
    string ProcessingDestination,
    IReadOnlyList<string> InputMediaTypes,
    IReadOnlyList<string> OutputMediaTypes)
{
    /// <summary>
    /// Optional artwork key the consumer resolves to an icon (for example a host brand-artwork
    /// key or a provider artwork key such as "llm-backend:ollama"). Null, empty or unknown means
    /// the consumer keeps its neutral glyph.
    /// </summary>
    public string? Brand { get; init; }

    /// <summary>
    /// Optional monochrome SVG path data ("d" attributes) the consumer renders in its own
    /// foreground when <see cref="Brand"/> resolves to nothing. Null or empty keeps the neutral glyph.
    /// </summary>
    public IReadOnlyList<string>? IconPaths { get; init; }
}
