using System;

namespace SkyCD.SDK.Capabilities.AiText;

/// <summary>
/// Machine-readable reason a plain-text generation request failed. Consumers map it to
/// actionable guidance without exposing provider output, which can contain credentials.
/// </summary>
public enum AiTextFailureKind
{
    /// <summary>The failure does not match a known actionable reason.</summary>
    Unknown = 0,

    /// <summary>The agent or provider process could not be launched.</summary>
    AgentNotStarted,

    /// <summary>The backend needs the user to sign in or provide credentials.</summary>
    AuthenticationRequired,

    /// <summary>The backend did not answer before the deadline.</summary>
    TimedOut,

    /// <summary>The selected target is no longer configured.</summary>
    TargetUnavailable,

    /// <summary>The backend returned no usable text.</summary>
    EmptyResult,

    /// <summary>The backend could not be reached over the network.</summary>
    NetworkUnreachable,

    /// <summary>The backend reported a usage or rate limit.</summary>
    RateLimited,

    /// <summary>The backend rejected the request (for example an API key, permission or quota problem).</summary>
    RequestRejected
}

/// <summary>
/// A plain-text generation request failed for a known, safely reportable reason.
/// The message carries only the fixed provider reason, never provider output.
/// </summary>
public sealed class AiTextGenerationException(AiTextFailureKind kind, string message, Exception? inner = null)
    : InvalidOperationException(message, inner)
{
    /// <summary>The actionable failure reason.</summary>
    public AiTextFailureKind Kind { get; } = kind;
}
