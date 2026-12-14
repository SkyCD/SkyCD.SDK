namespace SkyCD.SDK.Capabilities.ArtificialIntelligence;

/// <summary>Reasoning levels that a configured AI service can report.</summary>
public enum AIReasoning
{
    /// <summary>The provider chooses the reasoning level or does not expose a setting.</summary>
    Default = 0,

    /// <summary>Reasoning is disabled.</summary>
    None,

    /// <summary>A low reasoning effort.</summary>
    Low,

    /// <summary>A medium reasoning effort.</summary>
    Medium,

    /// <summary>A high reasoning effort.</summary>
    High
}
