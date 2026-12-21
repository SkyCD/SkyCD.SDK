using System.Collections.Generic;
using SkyCD.SDK.Localization;
using SkyCD.SDK.Tests.TestSupport;
using Xunit;
using YamlDotNet.Serialization;

namespace SkyCD.SDK.Tests.Localization;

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
    public void HostReceivesTheCatalogThroughTheRegistryContract()
    {
        var registry = new RecordingRegistry();

        _ = new StubCapability(registry);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Registered);
        Assert.Equivalent(new[] { "en", "lt" }, catalog.SupportedCultures);
        Assert.Contains("Catalog title", catalog.GetCatalog("en"));
        Assert.Null(catalog.GetCatalog("fr"));
    }

    [Fact]
    public void RegistryProvidesScopedLookupOperations()
    {
        ITranslationService registry = new RecordingRegistry();

        Assert.Equal("dialog.title", registry.Get("dialog.title"));
        Assert.Equal("dialog.title", registry.Format("dialog.title", 1));
    }

    private sealed class StubCapability
    {
        private static readonly EmbeddedTranslationCatalog Catalogs =
            new(typeof(StubCapability).Assembly, Prefix);

        public StubCapability(ITranslationService registry) =>
            registry.RegisterCatalog(Catalogs);
    }

    private sealed class RecordingRegistry : CatalogTranslationService
    {
        public EmbeddedTranslationCatalog? Registered { get; private set; }

        public override void RegisterCatalog(EmbeddedTranslationCatalog catalog) => Registered = catalog;
    }

    [Fact]
    public void SupportedCulturesAreEnglishAndLithuanian()
    {
        Assert.Equivalent(new[] { "en", "lt" }, Catalogs().SupportedCultures);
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
