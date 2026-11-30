namespace SkyCD.SDK.Capabilities.AiText;

/// <summary>A configured model or agent that can generate plain text.</summary>
/// <param name="Id">Stable identifier within the provider. The host qualifies it when exposing targets to consumers.</param>
/// <param name="DisplayName">User-facing model or agent name.</param>
/// <param name="ProcessingDestination">User-facing description of where input is processed.</param>
public sealed record AiTextTarget(string Id, string DisplayName, string ProcessingDestination);
