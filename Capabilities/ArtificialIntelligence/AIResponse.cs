namespace SkyCD.SDK.Capabilities.ArtificialIntelligence;

/// <summary>The generated response from a configured service.</summary>
/// <param name="Text">The text returned by the service.</param>
/// <param name="Files">Optional attachments returned with the response.</param>
public sealed record AIResponse(string Text, AttachedFile[]? Files = null);
