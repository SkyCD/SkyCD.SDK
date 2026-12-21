# Capability and service reference

[Plugin authoring guide](plugin-authoring.md) · [SDK installation](../README.md#installation)

The source folders mirror the public namespaces. All namespaces below are relative to `SkyCD.SDK`.
Capabilities are implemented by plugins. The host supplies services through constructor injection.
Each namespace links directly to the C# contracts and their XML API documentation.

## Files and sources

| Feature | Capability | Namespace |
| --- | --- | --- |
| Read a catalog format | `IFileReaderCapability` | [FileFormats.Reading](../src/SkyCD.SDK/FileFormats/Reading) |
| Save a catalog format | `IFileWriterCapability` | [FileFormats.Writing](../src/SkyCD.SDK/FileFormats/Writing) |
| Export-only format | `IFileExporterCapability` | [FileFormats.Writing](../src/SkyCD.SDK/FileFormats/Writing) |
| Detect formats by content or directory | `IContentAwareFileFormatCapability`, `IFolderAwareFileFormatCapability` | [FileFormats.Detection](../src/SkyCD.SDK/FileFormats/Detection) |
| Open catalog item contents | `ICatalogFileSourceCapability` | [Sources](../src/SkyCD.SDK/Sources) |
| Generate local files | `IFactorySourceCapability` | [Sources.Live](../src/SkyCD.SDK/Sources/Live) |
| Collect and download remote files | `IInternetSourceCapability` | [Sources.Live](../src/SkyCD.SDK/Sources/Live) |

File format descriptors and `IFileFormatService` are in [FileFormats](../src/SkyCD.SDK/FileFormats).
[FileFormats.DataLoss](../src/SkyCD.SDK/FileFormats/DataLoss) contains aggregate format compatibility reports.
Live source configuration contracts are in [Sources.Live.Configuration](../src/SkyCD.SDK/Sources/Live/Configuration).

## Scanning

| Feature | Capability | Namespace |
| --- | --- | --- |
| Exclude files while adding or scanning | `IContentFilterCapability` | [Scanning.ContentFiltering](../src/SkyCD.SDK/Scanning/ContentFiltering) |
| Extract or retrieve metadata | `IMetadataGathererCapability` | [Scanning.Metadata.Gathering](../src/SkyCD.SDK/Scanning/Metadata/Gathering) |
| Offer potential metadata matches | `IMetadataSuggestionsCapability` | [Scanning.Metadata.Suggestions](../src/SkyCD.SDK/Scanning/Metadata/Suggestions) |
| Register catalog property models | `ICatalogPropertyModelProviderCapability` | [Database.Catalog.Properties](../src/SkyCD.SDK/Database/Catalog/Properties) |

[Scanning.Indexing](../src/SkyCD.SDK/Scanning/Indexing) contains work items, a work queue and source requests for
additional indexed content.

## User interface

| Feature | Capability | Namespace |
| --- | --- | --- |
| Main and context menus | `IMenuPluginCapability` | [UI.Menu](../src/SkyCD.SDK/UI/Menu) |
| Toolbar controls | `IToolbarCapability` | [UI.Toolbars](../src/SkyCD.SDK/UI/Toolbars) |
| Options pages | `IPluginConfigurationCapability` | [UI.Configuration](../src/SkyCD.SDK/UI/Configuration) |
| Modal dialogs | `IModalPluginCapability` | [UI.Modal](../src/SkyCD.SDK/UI/Modal) |
| Status bar contributions | `IStatusBarContributionCapability` | [UI.StatusBar](../src/SkyCD.SDK/UI/StatusBar) |
| Searchable details columns | `IDetailsColumnsCapability` | [UI.Catalog.Columns](../src/SkyCD.SDK/UI/Catalog/Columns) |
| Catalog item decorations | `ICatalogItemDecorationsCapability` | [UI.Catalog.Decorations](../src/SkyCD.SDK/UI/Catalog/Decorations) |
| Item properties tabs | `IPropertiesTabsCapability` | [UI.Catalog.PropertiesTabs](../src/SkyCD.SDK/UI/Catalog/PropertiesTabs) |

Use [UI](../src/SkyCD.SDK/UI) for `IUserInterfaceService` and `IPluginIconResolver`.

## Console, AI and translation

| Feature | Capability | Namespace |
| --- | --- | --- |
| Console commands | `IConsolePluginCapability` | [Console](../src/SkyCD.SDK/Console) |
| AI service provider | `IArtifactIntelligentServicesProviderCapability` | [ArtificialIntelligence](../src/SkyCD.SDK/ArtificialIntelligence) |
| Automatic translation provider | `IAutomaticTranslatorCapability` | [Localization.AutomaticTranslation](../src/SkyCD.SDK/Localization/AutomaticTranslation) |

Console commands can opt into JSON with `IConsoleCommandJsonOutput`. Use `IConsoleCommandService` for host command access.

## Host services and shared models

| Purpose | Contract | Namespace |
| --- | --- | --- |
| Open catalogs and navigation | `ICatalogCollection`, `ICatalog` | [Database.Catalog](../src/SkyCD.SDK/Database/Catalog) |
| Catalog entries | `CatalogItem`, `ICatalogItemsCollection` | [Database.Catalog.Items](../src/SkyCD.SDK/Database/Catalog/Items) |
| Catalog and entry metadata | `PropertiesCollection`, `KnownPropertyKeys` | [Database.Catalog.Properties](../src/SkyCD.SDK/Database/Catalog/Properties) |
| Catalog property protection | `IEncryptedPropertyService`, `IHasSecretProperties` | [Database.Catalog.Properties.Security](../src/SkyCD.SDK/Database/Catalog/Properties/Security) |
| Catalog query operations | `CatalogQueryExtensions`, `CatalogUpdateSetters` | [Database.Catalog.Queries](../src/SkyCD.SDK/Database/Catalog/Queries) |
| Action history | `IActionLogCollection`, `IActionLogItem` | [Database.ActionLog](../src/SkyCD.SDK/Database/ActionLog) |
| Typed database collections | `IModel<TId>`, `IQueryableCollection<T, TId>` | [Database.Collections](../src/SkyCD.SDK/Database/Collections) |
| Plugin-specific settings and records | `IPluginDatabaseService`, `IPluginSettingsCollection`, `IPluginCollection` | [Database.PluginData](../src/SkyCD.SDK/Database/PluginData) |
| MIME type mappings | `IMimeTypeCollection` | [Database.MimeTypes](../src/SkyCD.SDK/Database/MimeTypes) |
| Temporary filesystem paths | `Directory.CreateTempDirectory`, `File.CreateTempFile`, `File.CopyToTempFileAsync` | [SkyCD.IO.FileSystem](https://github.com/SkyCD/SkyCD.IO.FileSystem) |
| HTTP requests and network availability | `IHttpClientService`, `INetworkAvailability` | [Networking](../src/SkyCD.SDK/Networking) |
| Localized text and translation requests | `ITranslationService`, `EmbeddedTranslationCatalog` | [Localization](../src/SkyCD.SDK/Localization) |
| Configured AI routing | `IArtifactIntelligentService` | [ArtificialIntelligence](../src/SkyCD.SDK/ArtificialIntelligence) |
| Services provided by plugin dependencies | `IPluginServiceContainer` | [Plugins](../src/SkyCD.SDK/Plugins) |
| Background work | `IBackgroundTask` | [Plugins](../src/SkyCD.SDK/Plugins) |
| Plugin identity and dependencies | `PluginIdAttribute`, `MinHostVersionAttribute`, `MaxHostVersionAttribute`, `RequiredPluginAttribute`, `NamedServiceAttribute` | [Attributes](../src/SkyCD.SDK/Attributes) |

Diagnostics use `Microsoft.Extensions.Logging.ILogger`.
