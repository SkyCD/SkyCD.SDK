using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.AiText;

/// <summary>A configured model or agent that can generate plain text.</summary>
/// <param name="Id">Stable identifier within the provider. The host qualifies it when exposing targets to consumers.</param>
/// <param name="DisplayName">User-facing model or agent name.</param>
/// <param name="ProcessingDestination">User-facing description of where input is processed.</param>
public sealed record AiTextTarget(string Id, string DisplayName, string ProcessingDestination)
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
