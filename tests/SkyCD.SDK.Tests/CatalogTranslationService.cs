using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Localization;
using SkyCD.SDK.Services;

namespace SkyCD.SDK.Tests;

internal class CatalogTranslationService : ITranslationService
{
    public virtual string Get(string key) => key;

    public virtual string Format(string key, params object[] arguments) => Get(key);

    public virtual void RegisterCatalog(EmbeddedTranslationCatalog catalog) { }

    public IReadOnlyList<SkyCD.SDK.Capabilities.AutoTranslation.ConfiguredAutomaticTranslator>
        ConfiguredAutomaticTranslators => [];

    public Task<string> DoAutomaticTranslatationAsync(string serviceId, string text, string? langFrom, string langTo,
        CancellationToken cancellationToken = default) => throw new System.NotSupportedException();
}
