using System.Collections.Generic;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class TranslationProviderTests
{
    [Fact]
    public void CatalogOnlyProviderReturnsKeysForLookups()
    {
        ITranslationProvider provider = new SnapshotProvider();

        Assert.Equal("ui.Title", provider.Get("ui.Title"));
        Assert.Equal("ui.Title", provider.Format("ui.Title", 1));
    }

    [Fact]
    public void FallbackCultureIsEnglish()
    {
        Assert.Equal("en", ITranslationProvider.FallbackCulture);
    }

    [Fact]
    public void SupportedCulturesDefaultToSnapshotKeys()
    {
        ITranslationProvider provider = new SnapshotProvider();

        Assert.Equivalent(new[] { "en", "lt" }, provider.GetSupportedCultures());
    }

    [Fact]
    public void CatalogDefaultsToSnapshotDocument()
    {
        ITranslationProvider provider = new SnapshotProvider();

        Assert.Equal("ui.Title: Title", provider.GetCatalog("en"));
        Assert.Null(provider.GetCatalog("fr"));
    }

    [Fact]
    public void CatalogRejectsBlankCulture()
    {
        ITranslationProvider provider = new SnapshotProvider();

        Assert.Throws<ArgumentException>(() => provider.GetCatalog(" "));
    }

    [Fact]
    public void LazyOverrideLoadsOnlyTheRequestedCulture()
    {
        var provider = new LazyProvider();
        ITranslationProvider lazy = provider;

        Assert.Equal("ui.Title: Pavadinimas", lazy.GetCatalog("lt"));
        Assert.Equal(0, provider.SnapshotReads);
        Assert.Equal(["lt"], provider.LoadedCultures);
    }

    private sealed class SnapshotProvider : ITranslationProvider
    {
        public IReadOnlyDictionary<string, string> GetTranslations() => new Dictionary<string, string>
        {
            ["en"] = "ui.Title: Title",
            ["lt"] = "ui.Title: Pavadinimas",
        };
    }

    private sealed class LazyProvider : ITranslationProvider
    {
        public int SnapshotReads { get; private set; }

        public List<string> LoadedCultures { get; } = [];

        public IReadOnlyDictionary<string, string> GetTranslations()
        {
            SnapshotReads++;
            return new Dictionary<string, string>();
        }

        public IReadOnlySet<string> GetSupportedCultures() => new HashSet<string> { "en", "lt" };

        public string? GetCatalog(string cultureName)
        {
            LoadedCultures.Add(cultureName);
            return cultureName == "lt" ? "ui.Title: Pavadinimas" : null;
        }
    }
}
