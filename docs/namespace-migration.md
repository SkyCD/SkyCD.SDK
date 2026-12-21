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
| `Capabilities` | `Properties` | `IHasSecretProperties` |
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
| `Capabilities.Cli` | `Cli` | All types in this namespace |
| `Capabilities.Cli.Exceptions` | `Cli.Exceptions` | All types in this namespace |
| `Capabilities.Configuration` | `UI.Configuration` | All types in this namespace |
| `Capabilities.ContentFiltering` | `ContentFiltering` | All types in this namespace |
| `Capabilities.FileFormats` | `FileFormats` | `FileFormatDescriptor` |
| `Capabilities.FileFormats` | `FileFormats.DataLoss` | `FileFormatDataLossAssessment`, `FileFormatDataLossAssessmentBuilder`, `FileFormatDataLossCategories`, `FileFormatDataLossItem`, `FileFormatDataLossRequest` |
| `Capabilities.FileFormats` | `FileFormats.DataLoss.Entries` | `FileFormatDataLossEntry`, `FileFormatDataLossFields`, `FileFormatEntryFieldSupport` |
| `Capabilities.FileFormats` | `FileFormats.Detection` | `IContentAwareFileFormatCapability`, `IFolderAwareFileFormatCapability` |
| `Capabilities.FileFormats` | `FileFormats.Reading` | `IFileReaderCapability` |
| `Capabilities.FileFormats` | `FileFormats.Security` | `IEncryptedPropertyService` |
| `Capabilities.FileFormats` | `FileFormats.Writing` | `IFileExporterCapability`, `IFileWriterCapability` |
| `Capabilities.Indexing` | `Indexing` | All types in this namespace |
| `Capabilities.Media` | `Metadata.Gathering` | `IMetadataGathererCapability`, `MediaProgress`, `MetadataGatheringInput`, `MetadataGatheringResult` |
| `Capabilities.Media` | `Metadata.Suggestions` | `IMetadataSuggestionsCapability`, `MetadataSuggestion` |
| `Capabilities.Media.Exceptions` | `Metadata.Gathering.Exceptions` | All types in this namespace |
| `Capabilities.Menu` | `UI.Menu` | All types in this namespace |
| `Capabilities.Modal` | `UI.Modal` | All types in this namespace |
| `Capabilities.Provisioning` | `Plugins` | All types in this namespace |
| `Capabilities.Sources` | `Sources` | `ICatalogFileSourceCapability` |
| `Capabilities.Sources` | `Sources.Live` | `ILiveSourceCapability`, `LiveSourceRefreshTask`, `LiveSourceType` |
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
| `Collections` | `Diagnostics` | `IActionLogCollection` |
| `Collections` | `Metadata.MimeTypes` | `IMimeTypeCollection` |
| `Collections` | `Storage.Collections` | `IQueryableCollection` |
| `Collections` | `Storage.PluginData` | `IPluginCollection`, `IPluginSettingsCollection`, `IPluginTemporaryCollection` |
| `Extensions` | `Catalog.Queries` | All types in this namespace |
| `Extensions.Exceptions` | `Catalog.Queries.Exceptions` | All types in this namespace |
| `Localization` | `Localization` | All types in this namespace |
| `Models` | `Catalog` | `ICatalog`, `ICatalogObject` |
| `Models` | `Catalog.Items` | `CatalogItem`, `CatalogItemContentsState`, `CatalogItemKind` |
| `Models` | `Diagnostics` | `ActionLogOperation`, `IActionLogItem` |
| `Models` | `Metadata.MimeTypes` | `MimeTypeMapping` |
| `Models` | `Storage.Collections` | `IModel` |
| `Plugins` | `Plugins` | All types in this namespace |
| `Properties` | `Properties` | All types in this namespace |
| `Services` | `ArtificialIntelligence` | `IArtifactIntelligentService` |
| `Services` | `Cli` | `ICliCommandService` |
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
| `DefaultRemoteCatalogMessageProvider` | `DefaultLiveSourceMessageProvider` |
| `IArtifactIntelligentServicesProvider` | `IArtifactIntelligentServicesProviderCapability` |
| `ICatalogFileSource` | `ICatalogFileSourceCapability` |
| `ICatalogPropertyModelProvider` | `ICatalogPropertyModelProviderCapability` |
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

## Live-source file transfers

FTP, SFTP, SMB and WebDAV plugins previously implemented `IRemoteCatalogFileSession` both on the protocol
connection object and on the live-source plugin. There are now two roles.

- A connected protocol session implements `Sources.Live.Sessions.ILiveSourceSession` or
  `ILiveSourceFileSession`. These contracts own and dispose connections, list entries and optionally copy files
  using paths within the server.
- A plugin supporting file downloads implements `Sources.Live.ILiveSourceFileTransferCapability`, which extends
  `ILiveSourceCapability` and copies files from registered catalog folders. The implementation uses the source
  registration to resolve and validate the path before delegating to the protocol connection.
  Host discovery and download dispatch use this capability.

Update explicit interface implementations on live-source plugins to use `ILiveSourceFileTransferCapability.CopyFileToAsync`
and connector implementations to use `ILiveSourceFileSession.CopyFileToAsync`.

## Localization

The remote connection message keys retain their existing literal values. The type-based keys returned by
`ExceptionTranslationKey.FromType` use the new CLR namespace and exception type names. Update translations
that depend on those generated keys.
