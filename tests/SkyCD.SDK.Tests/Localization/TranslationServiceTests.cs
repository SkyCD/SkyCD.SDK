using SkyCD.SDK.Localization;
using SkyCD.SDK.Tests.TestSupport;
using Xunit;

namespace SkyCD.SDK.Tests.Localization;

public sealed class TranslationServiceTests
{
    [Fact]
    public void DefaultLookupReturnsTheKey()
    {
        ITranslationService provider = new DefaultService();

        Assert.Equal("ui.Title", provider.Get("ui.Title"));
        Assert.Equal("ui.Title", provider.Format("ui.Title", 1));
    }

    [Fact]
    public void FallbackCultureIsEnglish()
    {
        Assert.Equal("en", ITranslationService.FallbackCulture);
    }

    private sealed class DefaultService : CatalogTranslationService;
}
