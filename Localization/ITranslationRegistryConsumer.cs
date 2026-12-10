namespace SkyCD.SDK.Localization;

/// <summary>Registers a plugin's embedded translation catalog with the host.</summary>
/// <remarks>
/// Implement this interface on an assembly-discovered
/// <see cref="SkyCD.SDK.Capabilities.IPluginCapability"/>. The host scopes the supplied
/// <see cref="ITranslationRegistry"/> to the plugin's translation namespace.
/// </remarks>
public interface ITranslationRegistryConsumer
{
    /// <summary>Hands the plugin's embedded translation catalog to the host registry.</summary>
    void InitializeTranslationRegistry(ITranslationRegistry registry);
}
