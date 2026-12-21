# SDK namespace migration (3.0.0-alpha.121)

The solution contains an SDK project under `src/SkyCD.SDK` and a test project under `tests/SkyCD.SDK.Tests`.
Source directories match the SDK namespaces. Capability interfaces extend `IPluginCapability` and end in
`Capability`. Supporting services, models, configuration objects and connection sessions have role-specific names.

Update imports, implemented interfaces, fully qualified references (including XAML) and exception translation keys
before recompiling the host and plugins against this preview. The package ID and assembly name remain `SkyCD.SDK`.

## Namespace layout

The namespaces below are relative to `SkyCD.SDK`. Where an old namespace spans multiple areas, the table lists the
replacement types belonging to each destination.

| Previous namespace | New namespace | Types in the destination |
| --- | --- | --- |
| `Attributes` | `Attributes` | All types in this namespace |
| `Capabilities` | `Plugins` | `IPluginCapability` |
| `Capabilities` | `Properties.Security` | `IHasSecretProperties` |
| `Capabilities.ArtificialIntelligence` | `ArtificialIntelligence` | `IArtifactIntelligentServicesProviderCapability`, `IArtificialIntelligenceService` |
| `Capabilities.ArtificialIntelligence` | `ArtificialIntelligence.Models` | `AIReasoningLevel`, `AIResponse`, `AttachedFile` |
| `Capabilities.ArtificialIntelligence.Exceptions` | `ArtificialIntelligence.Exceptions` | `AiGenerationException` |
| `Capabilities.ArtificialIntelligence.Exceptions` | `ArtificialIntelligence.Exceptions.Authentication` | `AiAgentNotStartedException`, `AiAuthenticationRequiredException` |
| `Capabilities.ArtificialIntelligence.Exceptions` | `ArtificialIntelligence.Exceptions.Connection` | `AiNetworkUnreachableException`, `AiTargetUnavailableException`, `AiTimedOutException` |
| `Capabilities.ArtificialIntelligence.Exceptions` | `ArtificialIntelligence.Exceptions.Requests` | `AiEmptyResultException`, `AiRateLimitedException`, `AiRequestRejectedException`, `AiUnknownFailureException` |
| `Capabilities.AutoTranslation` | `Localization.AutomaticTranslation` | All types in this namespace |
| `Capabilities.Catalog` | `Catalog.Contributions.Columns` | `CatalogComparisonMethod`, `IDetailsColumn`, `IDetailsColumnsCapability` |
| `Capabilities.Catalog` | `Catalog.Contributions.Decorations` | `ICatalogItemDecoration`, `ICatalogItemDecorationsCapability` |
| `Capabilities.Catalog` | `Catalog.Contributions.PropertiesTabs` | `EntryDetailsTabRequestEventArgs`, `ICatalogItemPropertiesTab`, `ICatalogItemPropertiesTabInstance`, `IPropertiesTabsCapability` |
| `Capabilities.Catalog` | `Catalog.PropertyModels` | `ICatalogPropertyModelProviderCapability` |
| `Capabilities.Catalog.Exceptions` | `Catalog.Contributions.Columns.Exceptions` | All types in this namespace |
| `Capabilities.Cli` | `Console` | All types in this namespace |
| `Capabilities.Cli.Exceptions` | `Console.Exceptions` | All types in this namespace |
| `Capabilities.Configuration` | `UI.Configuration` | All types in this namespace |
| `Capabilities.ContentFiltering` | `ContentFiltering` | All types in this namespace |
| `Capabilities.FileFormats` | `FileFormats` | `FileFormatDescriptor` |
| `Capabilities.FileFormats` | `FileFormats.DataLoss` | `FileFormatDataLossCollection`, `FileFormatDataLossCategories` (see data-loss migration below) |
| `Capabilities.FileFormats` | `FileFormats.Detection` | `IContentAwareFileFormatCapability`, `IFolderAwareFileFormatCapability` |
| `Capabilities.FileFormats` | `FileFormats.Reading` | `IFileReaderCapability` |
| `Capabilities.FileFormats` | `Properties.Security` | `IEncryptedPropertyService` |
| `Capabilities.FileFormats` | `FileFormats.Writing` | `IFileExporterCapability`, `IFileWriterCapability` |
| `Capabilities.Indexing` | `Indexing` | All types in this namespace |
| `Capabilities.Media` | `Metadata.Gathering` | `IMetadataGathererCapability`, `MediaProgress`, `MetadataGatheringInput`, `MetadataGatheringResult` |
| `Capabilities.Media` | `Metadata.Suggestions` | `IMetadataSuggestionsCapability`, `MetadataSuggestion` |
| `Capabilities.Media.Exceptions` | `Metadata.Gathering.Exceptions` | All types in this namespace |
| `Capabilities.Menu` | `UI.Menu` | All types in this namespace |
| `Capabilities.Modal` | `UI.Modal` | All types in this namespace |
| `Capabilities.Provisioning` | `Plugins` | All types in this namespace |
| `Capabilities.Sources` | `Sources` | `ICatalogFileSourceCapability` |
| `Capabilities.Sources` | `Sources.Live` | `ILiveSourceCapability`, `InternetSourceRefreshTask` |
| `Capabilities.Sources` | `Sources.Live.Configuration` | `ILiveSourceConfigurationArea`, `ILiveSourceConfigurationModel`, `ILiveSourceConnectionEndpoint` |
| `Capabilities.Sources.Exceptions` | `Sources.Exceptions` | All types in this namespace |
| `Capabilities.Sources.RemoteCatalog` | `Sources.Live.Connection` | `LiveSourceAuthMethod`, `LiveSourceCredentials`, `LiveSourceLocation`, `LiveSourceTlsMode`, `SecretSanitizer` |
| `Capabilities.Sources.RemoteCatalog` | `Sources.Live.Localization` | `DefaultLiveSourceMessageProvider`, `ILiveSourceMessageProvider`, `LiveSourceMessageKeys`, `LiveSourceMessages` |
| `Capabilities.Sources.RemoteCatalog` | `Sources.Live.Sessions` | `ILiveSourceFileSession`, `ILiveSourceSession`, `LiveSourceEntry` |
| `Capabilities.Sources.RemoteCatalog.Exceptions` | `Sources.Live.Exceptions.Authentication` | `LiveSourceAuthenticationException`, `LiveSourceHostKeyException` |
| `Capabilities.Sources.RemoteCatalog.Exceptions` | `Sources.Live.Exceptions.Connection` | `LiveSourceConnectionException`, `LiveSourcePlatformNotSupportedException`, `LiveSourcePortNotSupportedException`, `LiveSourceSchemeNotSupportedException` |
| `Capabilities.Sources.RemoteCatalog.Exceptions` | `Sources.Live.Exceptions.Listing` | `LiveSourceDirectoryNotFoundException`, `LiveSourceListingNotSupportedException` |
| `Capabilities.Sources.RemoteCatalog.Exceptions` | `Sources.Live.Exceptions.Tls` | `LiveSourceCertificateValidationException`, `LiveSourceTlsDataProtectionException`, `LiveSourceTlsException`, `LiveSourceTlsHandshakeException`, `LiveSourceTlsUpgradeException` |
| `Capabilities.Toolbars` | `UI.Toolbars` | All types in this namespace |
| `Capabilities.Ui` | `UI.Dialogs` | `QuestionButtons`, `QuestionResult` |
| `Capabilities.Ui` | `UI.StatusBar` | `IStatusBarContributionCapability`, `StatusBarIcon` |
| `Collections` | `Catalog` | `ICatalogCollection` |
| `Collections` | `Catalog.Items` | `ICatalogItemsCollection` |
| `Collections` | `Storage.ActionLog` | `IActionLogCollection` |
| `Collections` | `Metadata.MimeTypes` | `IMimeTypeCollection` |
| `Collections` | `Storage.Collections` | `IQueryableCollection` |
| `Collections` | `Storage.PluginData` | `IPluginCollection`, `IPluginSettingsCollection`, `IPluginTemporaryCollection` |
| `Extensions` | `Catalog.Queries` | All types in this namespace |
| `Extensions.Exceptions` | `Catalog.Queries.Exceptions` | All types in this namespace |
| `Localization` | `Localization` | All types in this namespace |
| `Models` | `Catalog` | `ICatalog`, `ICatalogObject` |
| `Models` | `Catalog.Items` | `CatalogItem`, `CatalogItemContentsState`, `CatalogItemKind` |
| `Models` | `Storage.ActionLog` | `ActionLogOperation`, `IActionLogItem` |
| `Models` | `Metadata.MimeTypes` | `MimeTypeMapping` |
| `Models` | `Storage.Collections` | `IModel` |
| `Plugins` | `Plugins` | All types in this namespace |
| `Properties` | `Properties` | All types in this namespace |
| `Services` | `ArtificialIntelligence` | `IArtifactIntelligentService` |
| `Services` | `Console` | `IConsoleCommandService` |
| `Services` | `FileFormats` | `IFileFormatService` |
| `Services` | `Localization` | `ITranslationService` |
| `Services` | `Networking` | `IHttpClientService`, `INetworkAvailability` |
| `Services` | `Storage` | `IPluginDatabaseService` |
| `Services` | `Storage.Temporary` | `IPluginTemporaryDirectoryLease`, `IPluginTemporaryFileLease`, `IPluginTemporaryFileService` |
| `Services` | `UI` | `IPluginIconResolver`, `IUserInterfaceService` |
| `Services` | `UI.StatusBar` | `IStatusBarProgress` |
| `Services.Exceptions` | `UI.Exceptions` | All types in this namespace |

## Renamed types

| Previous name | Replacement |
| --- | --- |
| `CliCommandDescriptor` | `ConsoleCommandDescriptor` |
| `CliCommandExecutionException` | `ConsoleCommandExecutionException` |
| `DefaultRemoteCatalogMessageProvider` | `DefaultLiveSourceMessageProvider` |
| `IArtifactIntelligentServicesProvider` | `IArtifactIntelligentServicesProviderCapability` |
| `ICatalogFileSource` | `ICatalogFileSourceCapability` |
| `ICatalogPropertyModelProvider` | `ICatalogPropertyModelProviderCapability` |
| `ICliCommandService` | `IConsoleCommandService` |
| `ICliPluginCapability` | `IConsolePluginCapability` |
| `IFileExporter` | `IFileExporterCapability` |
| `IFileReader` | `IFileReaderCapability` |
| `IFileWriter` | `IFileWriterCapability` |
| `ILiveSource` | `ILiveSourceCapability` |
| `IMetadataGatherer` | `IMetadataGathererCapability` |
| `IProvidesCatalogItemDecorations` | `ICatalogItemDecorationsCapability` |
| `IProvidesDetailsColumns` | `IDetailsColumnsCapability` |
| `IProvidesMetadataSuggestions` | `IMetadataSuggestionsCapability` |
| `IProvidesPropertiesTabs` | `IPropertiesTabsCapability` |
| `IProvidesToolbar` | `IToolbarCapability` |
| `IRemoteCatalogFileSession` | `ILiveSourceFileSession` |
| `IRemoteCatalogMessageProvider` | `ILiveSourceMessageProvider` |
| `IRemoteCatalogSession` | `ILiveSourceSession` |
| `IRemoteConnectionEndpoint` | `ILiveSourceConnectionEndpoint` |
| `IStatusBarContribution` | `IStatusBarContributionCapability` |
| `ISupportsJsonOutput` | `IConsoleCommandJsonOutput` |
| `OnlineMetadataCandidate` | `MetadataSuggestion` |
| `RemoteAuthMethod` | `LiveSourceAuthMethod` |
| `RemoteAuthenticationException` | `LiveSourceAuthenticationException` |
| `RemoteCatalogMessageKeys` | `LiveSourceMessageKeys` |
| `RemoteCatalogMessages` | `LiveSourceMessages` |
| `RemoteCertificateValidationException` | `LiveSourceCertificateValidationException` |
| `RemoteConnectionException` | `LiveSourceConnectionException` |
| `RemoteCredentials` | `LiveSourceCredentials` |
| `RemoteDirectoryNotFoundException` | `LiveSourceDirectoryNotFoundException` |
| `RemoteEntry` | `LiveSourceEntry` |
| `RemoteHostKeyException` | `LiveSourceHostKeyException` |
| `RemoteListingNotSupportedException` | `LiveSourceListingNotSupportedException` |
| `RemoteLocation` | `LiveSourceLocation` |
| `RemotePlatformNotSupportedException` | `LiveSourcePlatformNotSupportedException` |
| `RemotePortNotSupportedException` | `LiveSourcePortNotSupportedException` |
| `RemoteSchemeNotSupportedException` | `LiveSourceSchemeNotSupportedException` |
| `RemoteTlsDataProtectionException` | `LiveSourceTlsDataProtectionException` |
| `RemoteTlsException` | `LiveSourceTlsException` |
| `RemoteTlsHandshakeException` | `LiveSourceTlsHandshakeException` |
| `RemoteTlsMode` | `LiveSourceTlsMode` |
| `RemoteTlsUpgradeException` | `LiveSourceTlsUpgradeException` |

## File-format data-loss assessment

`IFileWriterCapability.AssessDataLossAsync` now returns `FileFormatDataLossCollection`. The old item,
request, entry snapshot, assessment builder and field-support types are removed. A writer can query counts
from the repository or increment category totals while streaming records.

```csharp
var loss = new FileFormatDataLossCollection();
loss.Add(FileFormatDataLossCategories.EntryIds, catalog.Items.LongCount());
loss.Add(FileFormatDataLossCategories.CatalogMetadata, catalog.Properties.Count);
var excessEntries = Math.Max(0, catalog.Items.LongCount() - 10_000);
loss.Add("The format supports at most 10,000 entries", excessEntries);
return loss;
```

Adding the same category repeatedly accumulates its 64-bit count. The collection stores one count per standard
enum category or distinct custom string reason. Use localized, display-ready custom reasons or fully qualified translation keys and reuse the same
reason for all affected values. Report each affected value or record once in its corresponding category.
The shared enum covers catalog entries, core status definitions, catalog metadata, entry fields, malformed
property values. Format-specific reasons such as compatibility warnings, unsupported text encoding,
legacy path restrictions, entry limits and plugin-owned data are supplied by the responsible plugin as
localized strings. For example, a legacy writer can call `Add("Names cannot be represented in Windows-1252", count)`
using its own translation.
Scan exclusions and AI scan exclusions are filters used when adding items; save assessments cover the
data present in the catalog.
Former `Entries` field names map to the corresponding common enum values, for example `id` to `EntryIds`,
`parentId` to `EntryParentIds`, `contentsState` to `EntryContentsStates`, and all `property:...`
values to `EntryProperties`.

A zero count explicitly acknowledges that a category was assessed and had no loss. The host can use
`ContainsKey` to determine whether a fallback assessment is needed, and `HasLoss` to decide whether to show
a dialog. When merging independent assessments, use `AddRange`. Avoid summing overlapping assessments of the
same underlying data. In particular, writers reporting a category must cover the whole category when the host
uses that result to replace a fallback.

Save, Export and Split warnings should call `loss.GetTranslatedItems(translator)` to display the localized
reason and positive count on each line. The SDK resolves standard categories with
`core.file_formats.data_loss.categories.<snake_case_category>` keys and formats each line with
`core.file_formats.data_loss.item_line` (arguments: localized reason and count). Supply translations for these
keys in the host, including a line format such as `{0} ({1:N0})`. Custom reasons may be full translation keys
or display-ready text. The SDK also provides read-only `CategoryCounts` and `CustomReasonCounts` for structured
reporting, such as console JSON output, and for checking category-level fallback assessments.
Reader compatibility advisories are reported as specific, localized custom reason strings so the user can
understand the actual compatibility issue requiring confirmation.
For legacy persisted catalog-scope summaries, read the old category/name/count records and map their counts to
the shared enum or localized reason strings without retaining sample names.

## Index work items

`IndexWorkItem.Properties` now uses the shared `SkyCD.SDK.Properties.PropertiesCollection` type.
Initialize each contributed item with a property collection or populate its default empty collection.
Use the property bag's typed `GetValue<T>` method when reading values.

## Live-source capabilities

The `LiveSourceType` enum and `ILiveSource.Type` property have been removed. Implement the corresponding
capability interface instead.

| Previous source type | Replacement capability |
| --- | --- |
| `LiveSourceType.SourceFactory` | `Sources.Live.IFactorySourceCapability` |
| `LiveSourceType.InternetSource` | `Sources.Live.IInternetSourceCapability` |

Both extend `ILiveSourceCapability` and inherit its configuration, registration and background-task contracts.
Factory sources provide their own tasks. Internet sources preserve hourly automatic refresh for opted-in folders.
The persisted `KnownPropertyKeys.LiveSourceType` key and plugin-defined `SupportedFolderTypes` IDs retain their values.

FTP, SFTP, SMB, WebDAV and MAGIX plugins previously implemented `IRemoteCatalogFileSession` both on the
connection object and on the live-source plugin.

- A connected protocol session implements `Sources.Live.Sessions.ILiveSourceSession` or
  `ILiveSourceFileSession` to list entries and optionally copy files using paths within the server.
- An Internet source plugin implements `IInternetSourceCapability.DownloadAsync(CatalogItem item, Stream destination,
  CancellationToken cancellationToken)`. It receives the current catalog item, resolves its source identity within the
  registered folder, and writes the file to the caller-owned destination stream.

Internet sources also implement `ExistsAsync(CatalogItem item, CancellationToken cancellationToken)` to check
whether the registered file still exists. Return false for a confirmed missing file and propagate authentication or
connection failures separately. The host can check availability before starting a drag-and-drop download.

Hosts discover sources by their capability interface and dispatch existence checks and downloads through
`IInternetSourceCapability`. Pass the catalog item after validating ownership of the registered source file. Connector implementations continue
using `ILiveSourceFileSession.CopyFileToAsync`. Metadata inspection remains available through
`ICatalogFileSourceCapability.OpenCatalogItemAsStreamAsync`.

## Localization

The remote connection message keys retain their existing literal values. The type-based keys returned by
`ExceptionTranslationKey.FromType` use the new CLR namespace and exception type names. Update translations
that depend on those generated keys.
