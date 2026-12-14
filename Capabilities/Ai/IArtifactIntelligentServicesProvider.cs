using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Ai;

/// <summary>Exposes the AI services currently configured and available for requests.</summary>
public interface IArtifactIntelligentServicesProvider : IPluginCapability
{
    /// <summary>Reads configured services without contacting their backends.</summary>
    IReadOnlyList<IAIService> AvailableAIServiceProviders { get; }
}
