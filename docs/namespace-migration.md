# SDK namespace migration (3.0.0-alpha.121)

The solution contains an SDK project under `src/SkyCD.SDK` and a test project under `tests/SkyCD.SDK.Tests`.
Source directories match the SDK namespaces. Capability interfaces extend `IPluginCapability` and end in
`Capability`. Supporting services, models and configuration objects have role-specific names.

Update imports, implemented interfaces, fully qualified references (including XAML) and exception translation keys
before recompiling the host and plugins against this preview. The package ID and assembly name remain `SkyCD.SDK`.

## Namespace layout

`Database` groups the persisted domains and their storage contracts. `Database.Catalog` models open catalogs and
their entries, `Database.ActionLog` models committed changes across collections, and `Database.Collections`
provides reusable database collection and model contracts. `Database.PluginData` provides plugin-owned settings
and data storage.
`FileSystem.Temporary` handles temporary file and directory leases for operations that need physical paths.
`Scanning` groups indexing, metadata gathering and lookup, and content filtering used when catalog entries are
added or updated. `Database.MimeTypes` provides the queryable MIME type mappings. `Database.Catalog.Properties`
groups property bags, known keys, model registration and property protection.

The namespaces below are relative to `SkyCD.SDK`. Where an old namespace spans multiple areas, the table lists the
replacement types belonging to each destination.

| Previous namespace | New namespace | Types in the destination |
| --- | --- | --- |
| `Attributes` | `Attributes` | All types in this namespace |
| `Capabilities` | `Plugins` | `IPluginCapability` |
| `Capabilities` | `Database.Catalog.Properties.Security` | `IHasSecretProperties` |
| `Capabilities.ArtificialIntelligence` | `ArtificialIntelligence` | `IArtifactIntelligentServicesProviderCapability`, `IArtificialIntelligenceService` |
| `Capabilities.ArtificialIntelligence` | `ArtificialIntelligence.Models` | `AIReasoningLevel`, `AIResponse`, `AttachedFile` |
| `Capabilities.ArtificialIntelligence.Exceptions` | `ArtificialIntelligence.Exceptions` | `AiGenerationException`, `AiTargetUnavailableException` |
| `Capabilities.AutoTranslation` | `Localization.AutomaticTranslation` | All types in this namespace |
| `Capabilities.Catalog` | `UI.Catalog.Columns` | `CatalogComparisonMethod`, `IDetailsColumn`, `IDetailsColumnsCapability` |
| `Capabilities.Catalog` | `UI.Catalog.Decorations` | `ICatalogItemDecoration`, `ICatalogItemDecorationsCapability` |
| `Capabilities.Catalog` | `UI.Catalog.PropertiesTabs` | `EntryDetailsTabRequestEventArgs`, `ICatalogItemPropertiesTab`, `ICatalogItemPropertiesTabInstance`, `IPropertiesTabsCapability` |
| `Capabilities.Catalog` | `Database.Catalog.Properties` | `ICatalogPropertyModelProviderCapability` |
| `Capabilities.Catalog.Exceptions` | `UI.Catalog.Columns.Exceptions` | All types in this namespace |
| `Capabilities.Cli` | `Console` | All types in this namespace |
| `Capabilities.Cli.Exceptions` | `Console.Exceptions` | All types in this namespace |
| `Capabilities.Configuration` | `UI.Configuration` | All types in this namespace |
| `Capabilities.ContentFiltering` | `Scanning.ContentFiltering` | All types in this namespace |
| `Capabilities.FileFormats` | `FileFormats` | `FileFormatDescriptor` |
| `Capabilities.FileFormats` | `FileFormats.DataLoss` | `FileFormatDataLossCollection`, `FileFormatDataLossCategories` (see data-loss migration below) |
| `Capabilities.FileFormats` | `FileFormats.Detection` | `IContentAwareFileFormatCapability`, `IFolderAwareFileFormatCapability` |
| `Capabilities.FileFormats` | `FileFormats.Reading` | `IFileReaderCapability` |
| `Capabilities.FileFormats` | `Database.Catalog.Properties.Security` | `IEncryptedPropertyService` |
| `Capabilities.FileFormats` | `FileFormats.Writing` | `IFileExporterCapability`, `IFileWriterCapability` |
| `Capabilities.Indexing` | `Scanning.Indexing` | All types in this namespace |
| `Capabilities.Media` | `Scanning.Metadata.Gathering` | `IMetadataGathererCapability`, `MediaProgress`, `MetadataGatheringInput`, `MetadataGatheringResult` |
| `Capabilities.Media` | `Scanning.Metadata.Suggestions` | `IMetadataSuggestionsCapability`, `MetadataSuggestion` |
| `Capabilities.Media.Exceptions` | `Scanning.Metadata.Gathering.Exceptions` | All types in this namespace |
| `Capabilities.Menu` | `UI.Menu` | `IMenuPluginCapability`, `IMenuItem`, `IPositionedMenuItem`, `IToggleableMenuItem` |
| `Capabilities.Modal` | `UI.Modal` | All types in this namespace |
| `Capabilities.Provisioning` | `Plugins` | All types in this namespace |
| `Capabilities.Sources` | `Sources` | `ICatalogFileSourceCapability` |
| `Capabilities.Sources` | `Sources.Live` | `ILiveSourceCapability`, `InternetSourceRefreshTask` |
| `Capabilities.Sources` | `Sources.Live.Configuration` | `ILiveSourceConfigurationArea`, `ILiveSourceConfigurationModel` |
| `Capabilities.Sources.Exceptions` | `Sources.Exceptions` | All types in this namespace |
| `Capabilities.Toolbars` | `UI.Toolbars` | All types in this namespace |
| `Capabilities.Ui` | `UI.Dialogs` | `QuestionButtons`, `QuestionResult` |
| `Capabilities.Ui` | `UI.StatusBar` | `IStatusBarContributionCapability`, `StatusBarIcon` |
| `Collections` | `Database.Catalog` | `ICatalogCollection` |
| `Collections` | `Database.Catalog.Items` | `ICatalogItemsCollection` |
| `Collections` | `Database.ActionLog` | `IActionLogCollection` |
| `Collections` | `Database.MimeTypes` | `IMimeTypeCollection` |
| `Collections` | `Database.Collections` | `IQueryableCollection` |
| `Collections` | `Database.PluginData` | `IPluginCollection`, `IPluginSettingsCollection`, `ITemporaryCollection` |
| `Extensions` | `Database.Catalog.Queries` | All types in this namespace |
| `Extensions.Exceptions` | `Database.Catalog.Queries.Exceptions` | All types in this namespace |
| `Localization` | `Localization` | All types in this namespace |
| `Models` | `Database.Catalog` | `ICatalog`, `ICatalogObject` |
| `Models` | `Database.Catalog.Items` | `CatalogItem`, `CatalogItemContentsState`, `CatalogItemKind` |
| `Models` | `Database.ActionLog` | `ActionLogOperation`, `IActionLogItem` |
| `Models` | `Database.MimeTypes` | `MimeTypeMapping` |
| `Models` | `Database.Collections` | `IModel` |
| `Plugins` | `Plugins` | All types in this namespace |
| `Properties` | `Database.Catalog.Properties` | All types in this namespace |
| `Services` | `ArtificialIntelligence` | `IArtifactIntelligentService` |
| `Services` | `Console` | `IConsoleCommandService` |
| `Services` | `FileFormats` | `IFileFormatService` |
| `Services` | `Localization` | `ITranslationService` |
| `Services` | `Networking` | `IHttpClientService`, `INetworkAvailability` |
| `Services` | `Database.PluginData` | `IPluginDatabaseService` |
| `Services` | `FileSystem.Temporary` | `ITemporaryDirectoryLease`, `ITemporaryFileLease`, `ITemporaryFileService` |
| `Services` | `UI` | `IPluginIconResolver`, `IUserInterfaceService` |
| `Services` | `UI.StatusBar` | `IStatusBarProgress` |
| `Services.Exceptions` | `UI.Exceptions` | All types in this namespace |

## Renamed types

| Previous name | Replacement |
| --- | --- |
| `CliCommandDescriptor` | `ConsoleCommandDescriptor` |
| `CliCommandExecutionException` | `ConsoleCommandExecutionException` |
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
| `IPluginTemporaryCollection` | `ITemporaryCollection` |
| `IPluginTemporaryDirectoryLease` | `ITemporaryDirectoryLease` |
| `IPluginTemporaryFileLease` | `ITemporaryFileLease` |
| `IPluginTemporaryFileService` | `ITemporaryFileService` |
| `IProvidesCatalogItemDecorations` | `ICatalogItemDecorationsCapability` |
| `IProvidesDetailsColumns` | `IDetailsColumnsCapability` |
| `IProvidesMetadataSuggestions` | `IMetadataSuggestionsCapability` |
| `IProvidesPropertiesTabs` | `IPropertiesTabsCapability` |
| `IProvidesToolbar` | `IToolbarCapability` |
| `IStatusBarContribution` | `IStatusBarContributionCapability` |
| `ISupportsJsonOutput` | `IConsoleCommandJsonOutput` |
| `OnlineMetadataCandidate` | `MetadataSuggestion` |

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

## Host notifications and catalog navigation

`IHostCommandApi` has been removed. Request `IUserInterfaceService` for `NotifyAsync` when a command
needs to show a non-blocking notification. Use `ICatalogCollection.SelectItemAsync(string id)` when navigating
to a catalog item; it takes the current catalog's string item ID and reports whether the entry was selected.
The former numeric navigation method only reported a status message.

## Index work items

`IndexWorkItem.Properties` now uses the shared `SkyCD.SDK.Database.Catalog.Properties.PropertiesCollection` type.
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

Internet source plugins implement `IInternetSourceCapability.DownloadAsync(CatalogItem item, Stream destination,
CancellationToken cancellationToken)`. It receives the current catalog item, resolves its source identity within the
registered folder, and writes the file to the caller-owned destination stream.

Internet sources also implement `ExistsAsync(CatalogItem item, CancellationToken cancellationToken)` to check
whether the registered file still exists. Return false for a confirmed missing file and propagate authentication or
connection failures separately. The host can check availability before starting a drag-and-drop download.

Hosts discover sources by their capability interface and dispatch existence checks and downloads through
`IInternetSourceCapability`. Pass the catalog item after validating ownership of the registered source file.
Metadata inspection remains available through `ICatalogFileSourceCapability.OpenCatalogItemAsStreamAsync`.
Plugins publish regular `CatalogItem` records for sources, using `Path` for the item path and the existing
`KnownPropertyKeys.LiveSourceRecordId` for the stable source identity when needed. The SDK no longer has a
separate remote entry model or file-session capability.

## Plugin-owned implementation types

FTP, SFTP, SMB, WebDAV and MAGIX plugins own the code for their connections, credentials, authentication methods,
TLS modes, endpoint models, directory entries, and connection sessions. The former
`Capabilities.Sources.RemoteCatalog` namespace and `IRemoteConnectionEndpoint` are removed from the SDK.
Move connector/session interfaces and transport models into the plugins that consume them. The protocol-specific
exception types and message provider from the remote catalog namespace also belong to the owning plugins, which
supply their own exception types and localized messages. The host and plugins that log diagnostic text own any
redaction needed before writing those diagnostics; the previous `SecretSanitizer` utility is removed from the SDK.
Consumers can use [Microsoft.Security.Utilities.Core](https://www.nuget.org/packages/Microsoft.Security.Utilities.Core/1.21.0)
to perform secret masking. Its detector supports configured patterns for source URL credentials and secret assignment
fields in addition to the precise built-in secret patterns. Configure those patterns where diagnostic text is handled.

AI providers own their concrete backend error types. The SDK retains the shared `AiGenerationException` base
and `AiTargetUnavailableException` for the host's service lookup contract. Providers can subclass the shared base
for their own authentication, network, agent, request and response failures. Resolve their display messages through
their plugin translation catalogs.

## Localization

The type-based keys returned by `ExceptionTranslationKey.FromType` use the CLR namespace and exception type
names. Update translations for moved SDK contracts and register localized messages for plugin-owned exception types
through the plugin translation catalog.
