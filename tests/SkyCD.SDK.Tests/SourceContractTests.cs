using SkyCD.SDK.Collections;
using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class SourceContractTests
{
    [Theory]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.Locations.ILocationApi")]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.Locations.ILocationApiConsumer")]
    [InlineData("SkyCD.SDK.Services.ICatalogService")]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.ICatalogImportPluginCapability")]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.ImportOutcome")]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.ICatalogAuxiliaryDataProvider")]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.CatalogAuxiliaryDataGroup")]
    [InlineData("SkyCD.SDK.Services.ICatalogLocationService")]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.ICatalogLifecyclePluginCapability")]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.CatalogLifecycle")]
    [InlineData("SkyCD.SDK.Services.ISourceRecordImporter")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.ISourceFactoryHostApi")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.ISourceFactoryHostConsumer")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.ISourceFactoryPluginCapability")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceRecordImport")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceFolderState")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceRecord")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceKind")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceDevice")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceConfiguration")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceDraft")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceProbeResult")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourcePreviewResult")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceDetectorSettings")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceDetectorDescriptor")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceDetectorParameter")]
    [InlineData("SkyCD.SDK.Capabilities.Sources.SourceFile")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.IAccountConnector")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.IAccountSession")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.AccountConnectionResult")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.AccountSessionStatus")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.AccountOwnedProduct")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.IAccountSyncProvider")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.IAccountSyncProviderConsumer")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.ImportedAccountRow")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.LicenseRecord")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.SubscriptionRecord")]
    [InlineData("SkyCD.SDK.Capabilities.Accounts.AccountNormalization")]
    public void RetiredSourceContractsAreAbsent(string name) =>
        Assert.Null(typeof(ICatalogCollection).Assembly.GetType(name));

    [Theory]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.ICatalogSaveHostApi")]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.ICatalogSaveHostConsumer")]
    public void RetiredCatalogSaveContractsAreAbsent(string name) =>
        Assert.Null(typeof(IFileFormatService).Assembly.GetType(name));

    [Theory]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.ICatalogFileWriter")]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.CatalogExportPart")]
    [InlineData("SkyCD.SDK.Capabilities.Catalog.CatalogExportPublication")]
    [InlineData("SkyCD.SDK.Capabilities.FileFormats.CatalogFileItem")]
    [InlineData("SkyCD.SDK.Capabilities.FileFormats.CatalogFileSection")]
    [InlineData("SkyCD.SDK.Capabilities.FileFormats.CatalogFileWriteRequest")]
    [InlineData("SkyCD.SDK.Capabilities.FileFormats.IDataLossAwareFileFormatCapability")]
    public void ExportDoesNotExposeIntermediateContracts(string name) =>
        Assert.Null(typeof(IFileFormatService).Assembly.GetType(name));
}
