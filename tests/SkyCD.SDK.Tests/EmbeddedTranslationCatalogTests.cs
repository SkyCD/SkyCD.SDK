using System.Collections.Generic;
using SkyCD.SDK.Localization;
using Xunit;
using YamlDotNet.Serialization;

namespace SkyCD.SDK.Tests;

public sealed class EmbeddedTranslationCatalogTests
{
    private const string Prefix = "SkyCD.SDK.Tests.Translations.";

    private static EmbeddedTranslationCatalog Catalogs() =>
        new(typeof(EmbeddedTranslationCatalogTests).Assembly, Prefix);

    [Fact]
    public void ConstructorRejectsMissingAssemblyOrPrefix()
    {
        Assert.Throws<ArgumentNullException>(() => new EmbeddedTranslationCatalog(null!, Prefix));
        Assert.Throws<ArgumentException>(() => new EmbeddedTranslationCatalog(typeof(object).Assembly, " "));
    }

    [Fact]
    public void InterfaceDispatchUsesTheClassImplementation()
    {
        ITranslationProvider provider = Catalogs();

        Assert.Equivalent(new[] { "en", "lt" }, provider.GetSupportedCultures());
        Assert.Contains("Catalog title", provider.GetCatalog("en"));
        Assert.Null(provider.GetCatalog("fr"));
        Assert.Equal(2, provider.GetTranslations().Count);
    }

    [Fact]
    public void HostReceivesTheCatalogThroughTheRegistryContract()
    {
        var consumer = new StubConsumer();
        var registry = new RecordingRegistry();

        consumer.InitializeTranslationRegistry(registry);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Registered);
        Assert.Equivalent(new[] { "en", "lt" }, catalog.GetSupportedCultures());
        Assert.Contains("Catalog title", catalog.GetCatalog("en"));
        Assert.Null(catalog.GetCatalog("fr"));
    }

    private sealed class StubConsumer : ITranslationRegistryConsumer
    {
        private static readonly EmbeddedTranslationCatalog Catalogs =
            new(typeof(StubConsumer).Assembly, Prefix);

        public void InitializeTranslationRegistry(ITranslationRegistry registry) =>
            registry.RegisterCatalog(Catalogs);

        public IReadOnlyDictionary<string, string> GetTranslations() => Catalogs.GetTranslations();
    }

    private sealed class RecordingRegistry : ITranslationRegistry
    {
        public EmbeddedTranslationCatalog? Registered { get; private set; }

        public void RegisterCatalog(EmbeddedTranslationCatalog catalog) => Registered = catalog;
    }

    [Fact]
    public void SupportedCulturesAreEnglishAndLithuanian()
    {
        Assert.Equivalent(new[] { "en", "lt" }, Catalogs().GetSupportedCultures());
    }

    [Fact]
    public void CatalogServesOnlyTheRequestedLanguage()
    {
        var catalogs = Catalogs();

        Assert.Contains("Catalog title", catalogs.GetCatalog("en"));
        Assert.DoesNotContain("Katalogo pavadinimas", catalogs.GetCatalog("en"));
        Assert.Contains("Katalogo pavadinimas", catalogs.GetCatalog("lt"));
    }

    [Fact]
    public void UnknownCulturesReturnNullSoTheHostFallsBackToEnglish()
    {
        var catalogs = Catalogs();

        Assert.Null(catalogs.GetCatalog("fr"));
        Assert.Null(catalogs.GetCatalog("not-a-culture"));
    }

    [Fact]
    public void BlankCultureIsRejected()
    {
        Assert.Throws<ArgumentException>(() => Catalogs().GetCatalog(" "));
    }

    [Fact]
    public void TranslationsMatchTheEmbeddedDocuments()
    {
        var catalogs = Catalogs();
        var snapshot = catalogs.GetTranslations();

        Assert.Equivalent(new[] { "en", "lt" }, snapshot.Keys);
        Assert.Equal(catalogs.GetCatalog("en"), snapshot["en"]);
        Assert.Equal(catalogs.GetCatalog("lt"), snapshot["lt"]);
    }

    [Fact]
    public void CatalogsParseToIdenticalFlatKeySets()
    {
        var catalogs = Catalogs();
        var english = Parse(catalogs.GetCatalog("en")!);
        var lithuanian = Parse(catalogs.GetCatalog("lt")!);

        Assert.Equivalent(english.Keys, lithuanian.Keys);
        Assert.All(english.Values, value => Assert.NotNull(value));
    }

    [Fact]
    public void EscapesAndBlockScalarsSurviveTheRoundTrip()
    {
        var english = Parse(Catalogs().GetCatalog("en")!);

        Assert.Contains("\n", english["ui.Body"]);
        Assert.Equal("line one\nline two", english["ui.Long"]);
    }

    private static Dictionary<string, string?> Parse(string yaml) =>
        new DeserializerBuilder().WithDuplicateKeyChecking().Build()
            .Deserialize<Dictionary<string, string?>>(yaml);
}
