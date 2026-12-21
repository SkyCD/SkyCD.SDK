using System.Collections.Generic;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.ArtificialIntelligence;

/// <summary>Exposes the AI services currently configured and available for requests.</summary>
public interface IArtifactIntelligentServicesProviderCapability : IPluginCapability
{
    /// <summary>Reads configured services without contacting their backends.</summary>
    IReadOnlyList<IArtificialIntelligenceService> AvailableAIServiceProviders { get; }
}
