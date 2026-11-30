namespace SkyCD.SDK.Capabilities.AiText;

/// <summary>Requests the host service for enabled plain-text generation providers.</summary>
public interface IAiTextGenerationConsumer : IPluginCapability
{
    /// <summary>Receives the host service for listing and invoking configured providers.</summary>
    void InitializeAiTextGeneration(IAiTextGenerationApi api);
}
