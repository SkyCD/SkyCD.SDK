namespace SkyCD.SDK.Capabilities.ArtificialIntelligence;

/// <summary>Receives the host's discovery service for all enabled AI providers.</summary>
public interface IAIServiceConsumer : IPluginCapability
{
    /// <summary>Supplies the provider collection used to select and invoke configured services.</summary>
    void InitializeAIServices(IArtifactIntelligentServicesProvider services);
}
