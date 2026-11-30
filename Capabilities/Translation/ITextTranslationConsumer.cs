namespace SkyCD.SDK.Capabilities.Translation;

/// <summary>Receives the text translator provided by an enabled plugin dependency.</summary>
public interface ITextTranslationConsumer
{
    /// <summary>Initializes the consumer with the resolved text translation service.</summary>
    void InitializeTextTranslation(ITextTranslationApi translation);
}
