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
    IReadOnlyList<string> OutputMediaTypes);
