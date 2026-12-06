namespace SkyCD.SDK.Localization;

/// <summary>Registers a plugin's embedded translation catalog with the host.</summary>
/// <remarks>
/// Implement this alongside the translation capability: the host injects its
/// <see cref="ITranslationRegistry"/> once, scoped to the plugin's namespace, instead of the plugin
/// forwarding each <see cref="ITranslationProvider"/> member. Follows the same initialize-injection
/// shape as the other host-service consumers.
/// </remarks>
public interface ITranslationRegistryConsumer
{
    /// <summary>Hands the plugin's embedded translation catalog to the host registry.</summary>
    void InitializeTranslationRegistry(ITranslationRegistry registry);
}
