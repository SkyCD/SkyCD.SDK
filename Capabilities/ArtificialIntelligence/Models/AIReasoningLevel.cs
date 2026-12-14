namespace SkyCD.SDK.Capabilities.ArtificialIntelligence;

/// <summary>Reasoning levels that a configured AI service can report.</summary>
public enum AIReasoningLevel
{
    /// <summary>No reasoning level is configured.</summary>
    None = 0,

    /// <summary>A low reasoning effort.</summary>
    Low,

    /// <summary>A medium reasoning effort.</summary>
    Medium,

    /// <summary>A high reasoning effort.</summary>
    High,

    /// <summary>An extra high reasoning effort.</summary>
    ExtraHigh,

    /// <summary>The maximum reasoning effort.</summary>
    Maximum
}
