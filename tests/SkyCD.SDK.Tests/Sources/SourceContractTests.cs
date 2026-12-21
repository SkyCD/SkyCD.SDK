using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.FileFormats;
using Xunit;

namespace SkyCD.SDK.Tests.Sources;

public sealed class SourceContractTests
{
    [Theory]
    [InlineData("ILocationApi")]
    [InlineData("ILocationApiConsumer")]
    [InlineData("ICatalogService")]
    [InlineData("ICatalogImportPluginCapability")]
    [InlineData("ImportOutcome")]
    [InlineData("ICatalogAuxiliaryDataProvider")]
    [InlineData("CatalogAuxiliaryDataGroup")]
    [InlineData("ICatalogLocationService")]
    [InlineData("ICatalogLifecyclePluginCapability")]
    [InlineData("CatalogLifecycle")]
    [InlineData("ISourceRecordImporter")]
    [InlineData("ISourceFactoryHostApi")]
    [InlineData("ISourceFactoryHostConsumer")]
    [InlineData("ISourceFactoryPluginCapability")]
    [InlineData("SourceRecordImport")]
    [InlineData("SourceFolderState")]
    [InlineData("SourceRecord")]
    [InlineData("SourceKind")]
    [InlineData("SourceDevice")]
    [InlineData("SourceConfiguration")]
    [InlineData("SourceDraft")]
    [InlineData("SourceProbeResult")]
    [InlineData("SourcePreviewResult")]
    [InlineData("SourceDetectorSettings")]
    [InlineData("SourceDetectorDescriptor")]
    [InlineData("SourceDetectorParameter")]
    [InlineData("SourceFile")]
    [InlineData("IAccountConnector")]
    [InlineData("IAccountSession")]
    [InlineData("AccountConnectionResult")]
    [InlineData("AccountSessionStatus")]
    [InlineData("AccountOwnedProduct")]
    [InlineData("IAccountSyncProvider")]
    [InlineData("IAccountSyncProviderConsumer")]
    [InlineData("ImportedAccountRow")]
    [InlineData("LicenseRecord")]
    [InlineData("SubscriptionRecord")]
    [InlineData("AccountNormalization")]
    public void RetiredSourceContractsAreAbsent(string name) =>
        Assert.DoesNotContain(typeof(ICatalogCollection).Assembly.GetExportedTypes(), type => type.Name == name);

    [Fact]
    public void ProtocolImplementationTypesDoNotLeakIntoTheSdk()
    {
        var exported = typeof(ICatalogCollection).Assembly.GetExportedTypes();
        string[] pluginOwnedTypes =
        [
            "ILiveSourceFileSession", "ILiveSourceSession", "LiveSourceEntry",
            "LiveSourceLocation", "LiveSourceCredentials", "LiveSourceAuthMethod", "LiveSourceTlsMode",
            "LiveSourceAuthenticationException", "ILiveSourceConnectionEndpoint", "ILiveSourceMessageProvider",
            "IRemoteCatalogFileSession", "IRemoteCatalogSession", "RemoteEntry", "RemoteLocation",
            "RemoteCredentials", "RemoteAuthMethod", "RemoteTlsMode", "RemoteAuthenticationException",
            "SecretSanitizer"
        ];

        Assert.All(pluginOwnedTypes, name => Assert.DoesNotContain(exported, type => type.Name == name));
    }

    [Theory]
    [InlineData("ICatalogSaveHostApi")]
    [InlineData("ICatalogSaveHostConsumer")]
    public void RetiredCatalogSaveContractsAreAbsent(string name) =>
        Assert.DoesNotContain(typeof(IFileFormatService).Assembly.GetExportedTypes(), type => type.Name == name);

    [Theory]
    [InlineData("ICatalogFileWriter")]
    [InlineData("CatalogExportPart")]
    [InlineData("CatalogExportPublication")]
    [InlineData("CatalogFileItem")]
    [InlineData("CatalogFileSection")]
    [InlineData("CatalogFileWriteRequest")]
    [InlineData("IDataLossAwareFileFormatCapability")]
    public void ExportDoesNotExposeIntermediateContracts(string name) =>
        Assert.DoesNotContain(typeof(IFileFormatService).Assembly.GetExportedTypes(), type => type.Name == name);
}
