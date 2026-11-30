namespace SkyCD.SDK.Capabilities.Ai;

/// <summary>Receives the host service for enabled AI generation targets.</summary>
public interface IAiGenerationConsumer : IPluginCapability
{
    /// <summary>Initializes the service used to list and invoke configured providers.</summary>
    void InitializeAiGeneration(IAiGenerationApi api);
}
