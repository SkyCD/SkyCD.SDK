using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Sources;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class SourceContractTests
{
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
