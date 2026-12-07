using System.Collections.Generic;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Capabilities.Sources;
using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class SourceContractTests
{
    [Fact]
    public void HostServicesAreConstructorDependenciesRatherThanCapabilities()
    {
        Assert.Equal(typeof(IPluginIconResolver).Namespace, typeof(ISourceRecordImporter).Namespace);
        Assert.False(typeof(IPluginCapability).IsAssignableFrom(typeof(ISourceRecordImporter)));
        Assert.Null(typeof(ISourceRecordImporter).Assembly.GetType("SkyCD.SDK.Capabilities.Sources.ISourceRecordHostApi"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("parent")]
    public void FolderStatePreservesIdentityAndCustomProperties(string? parentId)
    {
        IReadOnlyDictionary<string, string> properties = new Dictionary<string, string> { ["filter"] = "documents" };
        var folder = new SourceFolderState("source", parentId, "Inbox", properties);
        var (sourceId, catalogParentId, name, state) = folder;

        Assert.Equal("source", sourceId);
        Assert.Equal(parentId, catalogParentId);
        Assert.Equal("Inbox", name);
        Assert.Same(properties, state);
        Assert.Equal(folder, new SourceFolderState("source", parentId, "Inbox", properties));

        var cleared = folder with { Properties = new Dictionary<string, string>() };
        Assert.Empty(cleared.Properties);
        Assert.Equal(folder.SourceId, cleared.SourceId);
        Assert.Equal(folder.CatalogParentId, cleared.CatalogParentId);
        Assert.Equal(folder.Name, cleared.Name);
        Assert.Equal("documents", folder.Properties["filter"]);
    }

    [Fact]
    public void FolderOperationsExposeTypedAsyncContractsWithOptionalCancellation()
    {
        var read = typeof(ISourceRecordImporter).GetMethod(nameof(ISourceRecordImporter.ReadFoldersAsync));
        Assert.NotNull(read);
        Assert.Equal(typeof(Task<IReadOnlyList<SourceFolderState>>), read.ReturnType);
        var readParameters = read.GetParameters();
        Assert.Equal(2, readParameters.Length);
        Assert.Equal(typeof(string), readParameters[0].ParameterType);
        Assert.Equal(typeof(CancellationToken), readParameters[1].ParameterType);
        Assert.True(readParameters[1].HasDefaultValue);
        Assert.Null(readParameters[1].DefaultValue);

        var save = typeof(ISourceRecordImporter).GetMethod(nameof(ISourceRecordImporter.SaveFolderAsync));
        Assert.NotNull(save);
        Assert.Equal(typeof(Task), save.ReturnType);
        var saveParameters = save.GetParameters();
        Assert.Equal(3, saveParameters.Length);
        Assert.Equal(typeof(string), saveParameters[0].ParameterType);
        Assert.Equal(typeof(SourceFolderState), saveParameters[1].ParameterType);
        Assert.Equal(typeof(CancellationToken), saveParameters[2].ParameterType);
        Assert.True(saveParameters[2].HasDefaultValue);
        Assert.Null(saveParameters[2].DefaultValue);
    }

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

    [Theory]
    [InlineData(null, null)]
    [InlineData("/catalog.skycd", "parent")]
    public void SetupContextPreservesSelection(string? catalogPath, string? parentId)
    {
        var context = new SourceSetupContext(catalogPath, parentId);

        Assert.Equal(catalogPath, context.CatalogPath);
        Assert.Equal(parentId, context.CatalogParentId);
        Assert.Equal(context, new SourceSetupContext(catalogPath, parentId));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("/destination/document.pdf", "parent")]
    public void ImportPreservesTypedRecordData(string? filePath, string? parentId)
    {
        IReadOnlyList<string> segments = new[] { "Documents", "2026" };
        IReadOnlyDictionary<string, string> properties = new Dictionary<string, string> { ["category"] = "document" };
        var record = new SourceRecord("stable-id", segments, "Document", filePath, properties);
        IReadOnlyList<SourceRecord> records = new[] { record };
        var request = new SourceRecordImport("/catalog.skycd", "source", parentId, "/destination", records);

        Assert.Equal("/catalog.skycd", request.CatalogPath);
        Assert.Equal("source", request.SourceId);
        Assert.Equal(parentId, request.CatalogParentId);
        Assert.Equal("/destination", request.DestinationFolder);
        Assert.Same(records, request.Records);
        Assert.Equal("stable-id", request.Records[0].Id);
        Assert.Equal("Document", record.Name);
        Assert.Same(segments, record.FolderSegments);
        Assert.Equal(filePath, record.FilePath);
        Assert.Same(properties, record.Properties);
        Assert.Equal("document", record.Properties["category"]);
    }
}
