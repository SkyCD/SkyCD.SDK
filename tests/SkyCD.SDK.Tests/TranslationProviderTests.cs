using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class TranslationProviderTests
{
    [Fact]
    public void DefaultLookupReturnsTheKey()
    {
        ITranslationProvider provider = new DefaultProvider();

        Assert.Equal("ui.Title", provider.Get("ui.Title"));
        Assert.Equal("ui.Title", provider.Format("ui.Title", 1));
    }

    [Fact]
    public void FallbackCultureIsEnglish()
    {
        Assert.Equal("en", ITranslationProvider.FallbackCulture);
    }

    private sealed class DefaultProvider : ITranslationProvider;
}
