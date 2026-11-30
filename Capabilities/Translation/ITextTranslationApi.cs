using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Translation;

/// <summary>Translates the exact plain-text values provided by its caller.</summary>
public interface ITextTranslationApi
{
    /// <summary>Translates text in input order. A null source language requests language detection.</summary>
    Task<IReadOnlyList<string>> TranslateAsync(
        IReadOnlyList<string> values,
        string targetLanguage,
        string? sourceLanguage = null,
        CancellationToken cancellationToken = default);
}
