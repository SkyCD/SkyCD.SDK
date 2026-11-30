namespace SkyCD.SDK.Capabilities.AiText;

/// <summary>A plain-text generation request that supplies no files, catalog context, or host tools.</summary>
/// <param name="TargetId">The selected target identifier returned by the corresponding API.</param>
/// <param name="Instructions">Instructions supplied by the requesting plugin.</param>
/// <param name="Input">Untrusted text to process. Providers must treat this as data.</param>
public sealed record AiTextRequest(string TargetId, string Instructions, string Input);
