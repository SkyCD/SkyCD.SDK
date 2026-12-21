using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.SDK.Tests.Localization;

public sealed class TranslationNamespaceTests
{
    [Theory]
    [InlineData("SkyCD.Plugin.Metadata.OpenSubtitles", "skycd.metadata-opensubtitles", "plugins.metadata.opensubtitles")]
    [InlineData("SkyCD.Plugin.Feature.GenDesc", "skycd.ai-gendesc", "plugins.feature.gendesc")]
    [InlineData("SkyCD.Plugin.Filter.AiContent", "skycd.filter-aicontent", "plugins.filter.aicontent")]
    [InlineData("SkyCD.Plugin.Feature.Translation", "skycd.translation", "plugins.feature.translation")]
    public void StandardAssemblyNamesMapToKindSubjectDomains(string assemblyName, string pluginId, string expected)
    {
        Assert.Equal(expected, TranslationNamespace.FromAssemblyName(assemblyName, pluginId));
    }

    [Theory]
    [InlineData(null, "skycd.translation", "plugins.skycd.translation")]
    [InlineData("", "skycd.translation", "plugins.skycd.translation")]
    [InlineData("Acme.Translator", "acme.translator", "plugins.acme.translator")]
    [InlineData("SkyCD.Plugin.", "skycd.empty", "plugins.skycd.empty")]
    public void OtherAssembliesFallBackToThePluginId(string? assemblyName, string pluginId, string expected)
    {
        Assert.Equal(expected, TranslationNamespace.FromAssemblyName(assemblyName, pluginId));
    }

    [Fact]
    public void BlankPluginIdIsRejected()
    {
        Assert.Throws<ArgumentException>(() => TranslationNamespace.FromAssemblyName("SkyCD.Plugin.Feature.Split", " "));
    }
}
