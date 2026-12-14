using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.ArtificialIntelligence;

/// <summary>Exposes the AI services currently configured and available for requests.</summary>
public interface IArtifactIntelligentServicesProvider : IPluginCapability
{
    /// <summary>Reads configured services without contacting their backends.</summary>
    IReadOnlyList<IArtificialIntelligenceService> AvailableAIServiceProviders { get; }
}
