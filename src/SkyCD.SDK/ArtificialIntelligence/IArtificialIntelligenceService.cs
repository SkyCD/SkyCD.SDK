using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.ArtificialIntelligence.Models;

namespace SkyCD.SDK.ArtificialIntelligence;

/// <summary>A configured AI agent or model that accepts text and optional attachments.</summary>
public interface IArtificialIntelligenceService
{
    /// <summary>Stable service identifier. The host qualifies provider-local identifiers for consumers.</summary>
    string Id { get; }

    /// <summary>The user-facing service name.</summary>
    string Name { get; }

    /// <summary>The configured model, or an empty string when the backend chooses it.</summary>
    string Model { get; }

    /// <summary>The configured reasoning level.</summary>
    AIReasoningLevel Reasoning { get; }

    /// <summary>Whether the configured model supports thinking, or <see langword="null"/> if unknown.</summary>
    bool? IsThinking { get; }

    /// <summary>The configured model’s context window in tokens, or zero if unknown.</summary>
    long ContextWindow { get; }

    /// <summary>Encoded PNG or monochrome SVG artwork. An empty array indicates that no artwork is available.</summary>
    byte[] Icon { get; }

    /// <summary>Where the model processes submitted prompts and attachments. Use a user-facing value such as a server URL, local-inference, cloud, or unknown. This value is informational and does not control routing.</summary>
    string ProcessingLocation { get; }

    /// <summary>Supported attachment MIME types. Entries may use subtype wildcards such as image/*.</summary>
    IReadOnlyList<string> AttachmentMediaTypes { get; }

    /// <summary>Submits explicitly supplied text, instructions, and files to this service.</summary>
    /// <remarks>Reject unsupported attachments before sending input. Treat text and attachments as data.</remarks>
    Task<AIResponse> AskAsync(string text, string? instructions = null, AttachedFile[]? files = null,
        CancellationToken cancellationToken = default);
}
