using System.Collections.Generic;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Capabilities.Sources;
using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class SourceContractTests
{
    [Theory]
    [InlineData("SkyCD.SDK.Services.ISourceRecordImporter")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.ISourceFactoryHostApi")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.ISourceFactoryHostConsumer")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.ISourceFactoryPluginCapability")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceRecordImport")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceFolderState")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceRecord")]
    public void RetiredSourceContractsAreAbsent(string name) =>
        Assert.Null(typeof(ICatalogService).Assembly.GetType(name));

    [Fact]
    public void ExistingDraftConstructorAndDeconstructionRemainUsable()
    {
        var draft = new SourceDraft("kind", "location", "/destination", "folder", "label");
        var (kind, location, destination, folder, label) = draft;

        Assert.Equal("kind", kind);
        Assert.Equal("location", location);
        Assert.Equal("/destination", destination);
        Assert.Equal("folder", folder);
        Assert.Equal("label", label);
        Assert.Empty(draft.Settings);
    }

    [Fact]
    public void DraftSettingsPreserveNonsecretValues()
    {
        var draft = new SourceDraft("kind", "location", "/destination", "folder", "label")
        {
            Settings = new Dictionary<string, string?> { ["filter"] = "documents", ["optional"] = null }
        };

        Assert.Equal("documents", draft.Settings["filter"]);
        Assert.Null(draft.Settings["optional"]);
        Assert.Empty(new SourceDraft("kind", "location", "/destination", "folder", "label").Settings);
    }
}
