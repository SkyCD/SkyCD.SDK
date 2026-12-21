# Plugin authoring guide

[SDK installation](../README.md#installation) · [Capability and service reference](capability-reference.md)

## Create a plugin

Create a .NET 10 class library and reference `SkyCD.SDK`. Give the assembly a stable plugin ID and declare its
minimum compatible SkyCD host version. The host discovers concrete capability implementations and supplies their
constructor dependencies. A plugin can implement several capabilities in one assembly.

For example, the following file defines a plugin that excludes `.tmp` files during scanning.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Attributes;
using SkyCD.SDK.Scanning.ContentFiltering;

[assembly: PluginId("com.example.tempfilter")]
[assembly: MinHostVersion("3.0.0")]

public sealed class TemporaryFileFilter : IContentFilterCapability
{
    public Task<bool> ShouldExcludeAsync(string fileName, string? fullPath, long size,
        string mimeType, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(fileName.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase));
    }
}
```

Keep the assembly ID stable across releases because SkyCD uses it for persisted settings and plugin dependencies.
Every discoverable capability extends `IPluginCapability` and has a name ending in `Capability`. The
[reference](capability-reference.md) lists the available entry points and their companion services.

## Use host services

Request services through the capability's constructor. For example, take `ICatalogCollection` to access open
catalogs, `IPluginDatabaseService` to persist settings, and `ILogger` from `Microsoft.Extensions.Logging` to write
diagnostics. Accept the interfaces in constructors so tests can supply their own implementations. Use
`IsEnabled(LogLevel.Debug)` before expensive diagnostic work and keep credentials out of log messages.

For dependencies on another plugin, declare `[assembly: RequiredPlugin("provider.plugin.id")]` and request
`IPluginServiceContainer`. Resolve `GetService<TService>()` or `GetService("name")` during work after activation.
A named service uses `[NamedService("name")]`. Lookup searches the declared enabled dependencies and returns null
when a service is unavailable.

Implement a separate `IBackgroundTask` class for plugin-wide background work. `RescheduleInterval` is the delay in
seconds after each run completes, including failed runs. Zero runs once per plugin load. Respect cancellation in
`RunAsync` and in all other asynchronous capability callbacks.

## Read and update catalogs

`ICatalogCollection.Active` provides the current catalog. Each `ICatalog` contains its own properties and an
`ICatalogItemsCollection` of `CatalogItem` records. An item has a stable `Id`, `Kind`, `Name`, optional `ParentId`,
a virtual `Path`, and a `PropertiesCollection` for metadata and custom properties.

Query the storage host and materialize only the results you need. For example, this helper finds large entries.

```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Database.Catalog.Queries;

public static class Reports
{
    public static Task<List<CatalogItem>> LargeEntriesAsync(ICatalogCollection catalogs, CancellationToken ct) =>
        catalogs.Active.Items.Where(item => item.Size > 1_000_000_000).ToListAsync(ct);
}
```

Supported query fields include `Id`, `Name`, `ParentId`, `Status`, `Size` and `ChildrenCount`. Text comparisons are
case-sensitive. Unsupported query expressions throw `NotSupportedException`. Use count queries for counts and
`GetAll(ct)` for streaming large catalogs. Use `FindByIdAsync` for lookups and `UpsertAsync` or `DeleteAsync` for mutations.
An item bound to writable host storage supports `SaveAsync` after property edits. `ExecuteUpdateAsync` with
`CatalogUpdateSetters` supports targeted updates, including removing a property by setting its value to null.

Use `KnownPropertyKeys` for fields with defined host behavior. Give custom properties stable, globally unique keys.
SkyCD-owned internal keys use the `skycd.` prefix. Implement `IHasSecretProperties` to declare protected property
names, including dotted paths for fields of configuration objects. `IEncryptedPropertyService` provides host-managed
property encryption operations.

Use `ICatalogCollection.CreateTemporary()` for transient catalogs and dispose them after use. Catalog replacements
are subject to ownership checks. Use `SelectItemAsync(id, ct)` to navigate to a catalog entry in the Contents view.

## Persist plugin settings and data

Define a model implementing `IModel<TId>` with a stable typed ID. `IPluginDatabaseService` scopes collections to the
owning plugin. Use a single settings record for preferences and named collections for larger sets of records.

```csharp
using SkyCD.SDK.Database.Collections;
using SkyCD.SDK.Database.PluginData;

public sealed class PluginSettings : IModel<string>
{
    public string Id => "settings";
    public bool Enabled { get; set; }
    public string? DefaultFolder { get; set; }
}

public sealed class SettingsStore(IPluginDatabaseService storage)
{
    private readonly IPluginSettingsCollection<PluginSettings, string> settings =
        storage.GetSettingsCollection<PluginSettings, string>();

    public PluginSettings Read() => settings.Get();

    public void Save(PluginSettings value) => settings.Save(value);
}
```

`GetCollection<TRecord, TId>(name)` retrieves a named collection whose records have individual IDs. Preserve the
collection name and plugin ID to retain stored data across versions. Queryable collections support filtering,
ordering, paging and scalar operations such as `Any` and `LongCount`. Subscribe to `Changed` to react to successful
persistence, including settings written by another configuration page. The settings event carries a detached
snapshot. Use `CreateTemporaryCollection<TRecord, TId>` for transient database work and dispose it to delete its storage.

## Add file formats

Implement `IFileReaderCapability` to import a file or directory into the empty catalog supplied to `ReadAsync`.
Populate catalog properties and stream imported items into `catalog.Items.ReplaceAsync`. Preserve item and parent
IDs and the hierarchy where represented by the format. Describe the format through `FileFormatDescriptor` and use
`IContentAwareFileFormatCapability` or `IFolderAwareFileFormatCapability` when extension matching alone is insufficient.

Implement `IFileWriterCapability` to create a fresh output file and return its byte length from `WriteAsync`. For
export-only formats, implement `IFileExporterCapability`. Iterate `catalog.Items.GetAll(ct)` while encoding records,
keeping their order when supported by the format. Scan exclusions apply during item addition and scanning.

In `AssessDataLossAsync`, report information the format cannot represent. Count affected values using repository
queries or a streaming pass. A collection holds a single count for each distinct reason, even for millions of items.

```csharp
using SkyCD.SDK.FileFormats.DataLoss;

var loss = new FileFormatDataLossCollection();
loss.Add(FileFormatDataLossCategories.EntryProperties, 250);
loss.Add(FileFormatDataLossCategories.EntryProperties, 12);
loss.Add("example.format.record_limit", 35);
```

The standard reason accumulates to 262. The custom reason can be a registered translation key or localized text,
for example a format's record-count limit or field truncation. Reuse the reason across affected records. Report a
zero count when a standard category was assessed and had no loss, allowing the host to suppress fallback warnings.
The host uses `GetTranslatedItems(translator)` to display the localized reasons with positive counts.

## Publish live sources

Implement `IFactorySourceCapability` for locally generated file collections and `IInternetSourceCapability` for
remote files. Both extend `ILiveSourceCapability` and expose the same registered-folder lifecycle.

1. Declare stable source type IDs through `SupportedFolderTypes` and the model type through `ConfigurationModelType`.
2. Return an isolated `ILiveSourceConfigurationArea` from `CreateConfigurationAreaAsync`. The host validates even an
   unchanged area and persists its validated model before registration. A source with no editable fields still returns
   an area with a default model. Keep the initial model and catalog untouched while editing or validating the area.
3. In `RegisterAsync`, read the folder's configuration and establish the source. Publish ordinary `CatalogItem`
   records with stable IDs and parent IDs. Virtual file paths use slash-separated paths relative to the registered
   folder, with the last segment matching the item's `Name`. Factory files may provide `SourceFilePath` for host
   validation and import.
4. Return any per-folder background tasks from `CreateBackgroundTasks`. Internet sources have an hourly refresh
   by default while automatic refresh is enabled. Keep updates repeatable so refreshing a source avoids duplicates.
5. Release the folder's resources in `UnregisterAsync`. The host cancels folder tasks before calling this method.

Internet sources must implement `ExistsAsync(item, ct)` and `DownloadAsync(item, destination, ct)`. Resolve the file
within its registration using the catalog item's path, ID and, when needed, `KnownPropertyKeys.LiveSourceRecordId`.
Return false from `ExistsAsync` for a confirmed missing file. Report connection and authentication failures through
exceptions so the host can distinguish them from absence when handling drag and drop. Write the downloaded bytes to
the destination stream, leaving it open for the caller. The source plugin owns its transport, authentication,
connection sessions, protocol-specific models, errors and translated messages.

## Extend scanning and metadata

- `IContentFilterCapability.ShouldExcludeAsync` returns true to exclude an item during adding or scanning. The full
  local path may be absent, and the MIME type defaults to `application/octet-stream` when unknown.
- `IMetadataGathererCapability` contributes metadata during scanning or explicit lookups. Supply a stable `SourceId`,
  a display name and a fast `IsSupported(input)` check. During `GatherAsync`, publish supported scalar fields into the
  supplied properties and return `MetadataGatheringResult.Success(SourceId)` or `Skip(SourceId)` when declining input.
- `IMetadataSuggestionsCapability` provides candidate matches through `SuggestAsync` for the user to select.
- `MetadataGatheringInput.IndexQueue` allows a gatherer to add further indexing work, such as entries inside an archive.
  An `IndexWorkItem` includes a name, byte length, stream factory and optional initial `PropertiesCollection`. Each
  factory invocation must return a fresh readable stream that the host can dispose.

A gatherer receives source facts, such as filename, MIME type and path or URL. `Stream` opens lazily and shares the
callback's read budget. Leave the host-owned stream open. `OpenFileStream(offset, length)` provides bounded reads.
A seekable stream preserves its position, while a forward-only stream supports offset zero from its current position.
Use shared streams and ranges sequentially within the callback and dispose the range after reading.

## Integrate with the user interface

Choose the UI capability for the surface being extended. Menu contributions define a stable command ID, translated
title, location and execution callback that receives the active catalog and selected items. Keep enabled and visible
checks inexpensive and free of side effects. Other capabilities add toolbars, modals, status information, catalog
columns, decorations or properties tabs. See the [reference](capability-reference.md#user-interface).

For an Options page, expose `IPluginConfigurationPage` objects from `IPluginConfigurationCapability.ConfigurationPages`
using local page IDs. Each page creates an isolated `IPluginConfigurationPageInstance` for its editing session.
Provide the view through `Content`, report changes with `IsChanged`, and validate through `ValidateAsync`. The host
validates all changed instances before committing them. Persist the validated edits and clear the changed state in
`CommitAsync`. Disposal aborts any uncommitted changes. Catalog properties tabs follow a similar lifecycle.

The UI contracts use `object` for framework-specific values. The host expects compatible controls for an embedded
view and displays them on the UI thread. `IUserInterfaceService` supplies `NotifyAsync`, disposable status messages,
progress bars, registered configuration pages and details columns. To open another page in Options, find it in
`AvailableConfigurationPages` using its qualified ID (`plugin:pluginId/pageId`) and call `OpenAsync`.

## Localize, access files and communicate with services

Use `ITranslationService.RegisterCatalog` with an `EmbeddedTranslationCatalog` during construction to register
embedded translations. Resolve labels and messages with `Get` and parameterized messages with `Format`.
English is the fallback language and a missing translation returns the original key. Keep plugin-specific exception
messages in the plugin's translation catalog, using `IExceptionTranslationArguments` for safe formatting arguments.

Use `SkyCD.IO.FileSystem` when a library requires physical file paths. `Directory.CreateTempDirectory` creates a
workspace whose disposal closes temporary file streams and removes its contents, including database sidecars.
`TemporaryDirectory.GetFilePath` reserves a path for external libraries, and `File.CopyToTempFileAsync` copies
remaining source bytes into an owned temporary file. Close its stream before passing the path to readers that need
exclusive file sharing. The caller retains ownership of the source stream.

```csharp
using FsDirectory = SkyCD.IO.FileSystem.Directory;
using FsFile = SkyCD.IO.FileSystem.File;

using var workspace = FsDirectory.CreateTempDirectory("skycd-plugin-");
using var snapshot = await FsFile.CopyToTempFileAsync(source, workspace.GetFilePath("catalog.db"), cancellationToken);
await snapshot.Stream.DisposeAsync();
// Open snapshot.Path with the file-based library while the leases are alive.
```

Use `IHttpClientService` for HTTP requests with per-origin request pacing and `INetworkAvailability` to inspect
network availability. The caller owns the HTTP request and response and handles cancellation while reading the body.
For AI features, use `IArtifactIntelligentService` to access the host's configured providers. To contribute a provider,
implement `IArtifactIntelligentServicesProviderCapability` and publish `IArtificialIntelligenceService` instances.
Automatic language translation uses `ITranslationService` and `IAutomaticTranslatorCapability`.

## Test a plugin

Test the capability by supplying fake host services and invoking its callbacks with representative catalog data.
For IO work, cover cancellation, unavailable files, forward-only streams and disposal. Test configuration validation
and persistence separately. Exercise format readers and writers with a small catalog and, where possible, a large
streamed catalog to check that memory usage stays bounded. Build against the SDK version targeted by the host and
check the integration in SkyCD with the plugin enabled.
