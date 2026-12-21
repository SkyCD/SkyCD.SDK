[![License](https://img.shields.io/github/license/SkyCD/SkyCD.SDK?style=flat-square&label=license&color=blue&logo=opensourceinitiative&logoColor=white)](https://github.com/SkyCD/SkyCD.SDK/blob/main/LICENSE)
[![Release](https://img.shields.io/github/v/tag/SkyCD/SkyCD.SDK?style=flat-square&sort=semver&logo=github&logoColor=white&label=release&color=brightgreen)](https://github.com/SkyCD/SkyCD.SDK/releases)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.SDK/nuget.yml?style=flat-square&branch=main&logo=github&logoColor=white&label=build)](https://github.com/SkyCD/SkyCD.SDK/actions/workflows/nuget.yml?branch=main)
[![NuGet downloads](https://img.shields.io/nuget/dt/SkyCD.SDK?style=flat-square&logo=nuget&logoColor=white&label=NuGet%20downloads)](https://www.nuget.org/packages/SkyCD.SDK)
[![.NET](https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2FSkyCD%2FSkyCD.SDK%2Fmain%2Fsrc%2FSkyCD.SDK%2FSkyCD.SDK.csproj&query=%2F%2FTargetFramework%5B1%5D&label=.NET&color=512BD4&logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/core/versions/)

# SkyCD.SDK

SkyCD catalogs physical and digital media collections, and plugins are the add-ins that give it new file formats,
online sources, menu entries and settings pages. This package holds the interfaces a plugin implements and the data
shapes the program and the plugin pass back and forth. It contains no behavior of its own.

## Why this library?

SkyCD decides whether an assembly is a plugin by looking for the capability interfaces and the identity attributes
defined here, so a plugin built without this package is never found, never loaded, and never called. This package is
also where the two sides agree in advance on what a plugin may ask the program for and what the program may ask a
plugin to do, which is why both are built against the same one.

## Installation

### From the SkyCD NuGet feed

Packages go to GitHub Packages at `https://nuget.pkg.github.com/SkyCD/index.json`, conventionally under the source
name `skycd`; this repository ships no `NuGet.config` of its own. GitHub Packages needs a token with the
`read:packages` scope even for public packages, so use a classic personal access token or a GitHub Actions token with
package read access, and map the feed to `SkyCD.*` identifiers with `<packageSourceMapping>`. Map `SkyCD.IO.FileSystem` and `GirCore.*` to NuGet.org.

```powershell
dotnet nuget add source https://nuget.pkg.github.com/SkyCD/index.json --name skycd
dotnet add package SkyCD.SDK --version 3.0.0-alpha.121
```

### From source

Clone `https://github.com/SkyCD/SkyCD.SDK`, then restore and build the project files directly using the .NET SDK that
`global.json` pins; the solution separates the SDK project in `src/SkyCD.SDK` from its tests in `tests/SkyCD.SDK.Tests`.

```sh
dotnet restore SkyCD.SDK.slnx --locked-mode
dotnet pack src/SkyCD.SDK/SkyCD.SDK.csproj --configuration Release --no-restore --output artifacts
dotnet nuget add source "$PWD/artifacts" --name skycd-sdk-local
```

## Usage

A plugin declares identity with assembly attributes and
implements capability interfaces; the host injects services.

### Plugin identity and capabilities

The five attributes (`PluginIdAttribute`, `MinHostVersionAttribute`, `MaxHostVersionAttribute`,
`RequiredPluginAttribute`, `NamedServiceAttribute`) are in
[`SkyCD.SDK.Attributes`](src/SkyCD.SDK/Attributes).

```csharp
using SkyCD.SDK.Attributes;
using SkyCD.SDK.UI.Configuration;

[assembly: PluginId("com.example.myplugin")]
[assembly: MinHostVersion("3.0.0")]
public sealed class MyPlugin : IPluginConfigurationCapability
{
    // Implement each capability member the host calls.
}
```

The public namespaces follow the source directories and group contracts by feature area under `SkyCD.SDK`.
Every discoverable capability interface inherits `SkyCD.SDK.Plugins.IPluginCapability` directly or indirectly
and ends in `Capability`. Related service interfaces, request and result types, and callbacks live alongside
the feature they support. See [the namespace and capability migration guide](docs/namespace-migration.md)
for the full layout and replacement names. The stream given to `IFileWriterCapability.WriteAsync` is forward-only and writers keep its order when
the format allows. Writers report preflight loss through `FileFormatDataLossCollection`; call
`Add(FileFormatDataLossCategories.EntryProperties, count)` to accumulate affected values by category.
Use `Add(reason, count)` for a format-specific translation key or localized reason, and reuse the same reason for all affected values.
Call `GetTranslatedItems(translator)` to obtain the translated reasons and their counts for display.
Use repository count queries or streaming enumeration to keep only aggregate counts.
Contract changes follow the [SDK
versioning policy](https://github.com/SkyCD/SkyCD/blob/main/docs/plugins/sdk-versioning-policy.md), and authoring
guides are in <https://github.com/SkyCD/SkyCD/tree/main/docs/plugins>.

### Services, storage and diagnostics

Host services are constructor parameters, which keeps a capability testable with fakes: `ICatalogCollection` for catalogs,
catalog records and live sources, `IMimeTypeCollection` for MIME type mappings, `IPluginDatabaseService` for typed plugin settings and data collections, and
`Microsoft.Extensions.Logging.ILogger` for diagnostics. Application-scoped storage needs no open catalog, and
migrating storage needs only the same plugin ID and table names.

```csharp
using System.Linq;
using SkyCD.SDK.Plugins;
using Microsoft.Extensions.Logging;
using SkyCD.SDK.Database.Collections;
using SkyCD.SDK.Database.PluginData;

public sealed class PluginSettings : IModel<string>
{
    public string Id => "settings";
    public bool Enabled { get; set; }
    public string? DefaultFolder { get; set; }
}

public sealed class TrustedHost : IModel<string>
{
    public string Id { get; set; } = string.Empty;
    public string Fingerprint { get; set; } = string.Empty;
}

public sealed class TrustCapability(IPluginDatabaseService storage, ILogger logger) : IPluginCapability
{
    private readonly IPluginSettingsCollection<PluginSettings, string> settings = storage.GetSettingsCollection<PluginSettings, string>();
    private readonly IPluginCollection<TrustedHost, string> trustedHosts = storage.GetCollection<TrustedHost, string>("trusted-hosts");

    public void Trust(string hostKey, string fingerprint)
    {
        logger.LogDebug("Storing a trusted host key for {HostKey}.", hostKey);
        trustedHosts[hostKey] = new TrustedHost { Id = hostKey, Fingerprint = fingerprint };
    }

    public bool IsTrusted(string hostKey) =>
        trustedHosts.Any(host => host.Id == hostKey);
}
```

All plugins share the settings table, but each plugin only reads and writes its own record through
`GetSettingsCollection<TSettings, TId>()`. Lists and advanced data use plugin-owned collections retrieved by name through
`GetCollection<TRecord, TId>(name)`; each collection is isolated to the owning plugin, keeps records typed through
`IModel<TId>`, whose typed `Id` identifies each record within its collection. `IQueryableCollection<T, TId>` runs
filters, ordering, paging, scalar projections, `Count`, `LongCount` and `Any` in the storage host. Unsupported query expressions throw `NotSupportedException`. Use `CreateTemporaryCollection<TRecord, TId>` for
short-lived data that is removed when the returned collection is disposed.

All `IQueryableCollection<T, TId>` collections expose `Changed`, which reports affected records after successful backing-store changes.
Plugins can react to committed settings changes via the inherited `IPluginSettingsCollection<TSettings, TId>.Changed` event.
Read the current settings with `Get()` when initializing the capability and subscribe to receive the new model after
successful persistence, including changes from other pages. Uncommitted UI edits do not raise this event. UI models
can implement `INotifyPropertyChanged` independently if their controls need live updates.

The host applies its configured logging filters. Use `IsEnabled(LogLevel.Debug)` to guard expensive diagnostic work,
and keep credentials out of messages. Plugins migrating from the previous SDK must change their constructor parameter
to `Microsoft.Extensions.Logging.ILogger`, use the corresponding Microsoft `LogLevel` members or logging extension
methods, and replace `MinimumLevel` checks with `IsEnabled` calls before rebuilding.

### Catalog reads, live sources and metadata

Queries run in the catalog store, so filter on the supported fields (`Id`, `Name`, `ParentId`, `Status`, `Size`,
`ChildrenCount`) only, compare text case-sensitively, and materialize asynchronously.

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
        catalogs.Active.Items
            .Where(record => record.Size > 1_000_000_000).ToListAsync(ct);
}
```

An `ILiveSourceCapability` returns an embedded `ILiveSourceConfigurationArea` from `CreateConfigurationAreaAsync`. The host passes the folder type, catalog path, target parent and optional initial configuration.
On creation, the host validates the area even if unchanged, then reads `Configuration` to retrieve its validated
typed model. The host persists that model on the folder before
`RegisterAsync`. A source without editable fields supplies an area with its default configuration. Use the folder's token to upsert and delete
records with stable IDs and a relative catalog path or an authorized physical path, upsert the folder's own ID
to change its configuration, and declare credential names with `IHasSecretProperties`. Gatherers implement
`IMetadataGathererCapability` with a `MetadataGatheringInput` containing the source path, URL and file information,
return `MetadataGatheringResult.Skip` to decline input, and read description fields from
`KnownPropertyKeys.PreferredName` and `KnownPropertyKeys.Tags`. `IUserInterfaceService.AvailableConfigurationPages` exposes host-bound configuration pages keyed by
`plugin:pluginId/pageId`. Call the selected page’s `OpenAsync` to open it in Options.
`AvailableDetailsColumns` provides the searchable `IDetailsColumn` contributions and their supported comparisons.

Source plugins implement `IFactorySourceCapability` for locally produced files or
`IInternetSourceCapability` for entries collected from remote services. Both extend `ILiveSourceCapability`.
Internet sources check remote file availability using `ExistsAsync(CatalogItem item, CancellationToken)`,
download a cataloged file using `DownloadAsync(CatalogItem item, Stream destination, CancellationToken)`
and receive hourly refresh tasks by default when enabled. Factory sources supply their own background tasks.
Internet source plugins publish ordinary `CatalogItem` records and own their connection sessions, authentication
and transport settings, protocol errors, and localized messages. Declare protected catalog properties through `IHasSecretProperties` and use the shared
`IEncryptedPropertyService` during host-managed property protection operations.

Metadata gatherers that offer possible provider matches implement `IMetadataSuggestionsCapability`
and return `MetadataSuggestion` records from `SuggestAsync`.

For catalog-bound background work, implement `ILiveSourceCapability.RegisterAsync` and `UnregisterAsync` and return
standalone `IBackgroundTask` instances from `CreateBackgroundTasks`. SkyCD starts these tasks for each
registered folder and cancels them before unregistration. Plugin-wide background work uses standalone
`IBackgroundTask` implementations discovered from the plugin assembly. These contracts replace
`IActivatablePluginCapability`, which was removed in SDK 3.0.0-alpha.101.

Plugins expose `IPluginConfigurationPage` objects in `IPluginConfigurationCapability.ConfigurationPages`, keyed by
local page IDs. Each plugin-defined `IPluginConfigurationPage` creates a new isolated
`IPluginConfigurationPageInstance` for an Options session. Both configuration variants inherit `IConfigurationArea`
for content, change tracking and validation. An Options page chooses the settings models and storage it needs and exposes
`CommitAsync` and `AbortAsync`. `ValidateAsync` returns a boolean and the page instance owns its
validation error display. On Save, the host validates all changed pages before committing any of them. `CommitAsync` persists that page's validated changes and resets the
changed state after a successful save. Disposal automatically calls `AbortAsync` if `IsChanged` is true, so a page's
changes need to be committed to be retained. `AbortAsync` can revert uncommitted changes or release resources; its
default implementation completes immediately for isolated instances. An instance that implements its own disposal
must preserve the conditional abort before releasing resources.
`IUserInterfaceService.AvailableConfigurationPages` exposes the same page contract with qualified IDs and host-bound
navigation. A contributed page can delegate its `OpenAsync` to the corresponding host-bound page in this registry.

### Depending on another plugin

Declare each provider with `[assembly: RequiredPlugin("plugin.id")]` and request
`IPluginServiceContainer` from `SkyCD.SDK.Plugins` in the consumer's constructor.
Resolve services when performing work after activation using `GetService<TService>()` or
`GetService("name")` for a `[NamedService("name")]` class. Lookup searches declared enabled dependencies
in declaration order and returns null for an unavailable service. AI providers expose services through
`IArtifactIntelligentServicesProviderCapability.AvailableAIServiceProviders`, or a consumer takes the host's
`IArtifactIntelligentService` and calls `AskAsync`.

What a caller has to know: host methods take an optional `CancellationToken`, and most observable members return
null rather than throwing (`FindByIdAsync`, `IPluginCollection.FindById`); exceptions stay for failures such as
`PluginIconResolutionException` and `AiTargetUnavailableException`. AI providers can define their own failures
by extending `AiGenerationException`. Ownership is explicit:
`ICatalogFileSourceCapability.OpenCatalogItemAsStreamAsync` yields a caller-owned stream, `IFileReaderCapability.ReadAsync` populates
the supplied `ICatalog`, `MetadataGatheringInput` closes its file on `Dispose`, and `IPluginTemporaryFileLease` and
`IUserInterfaceService.ShowStatusMessage` hand back disposables. Use `IUserInterfaceService.NotifyAsync`
for a non-blocking notification and `ICatalogCollection.SelectItemAsync` to navigate to a catalog entry.
Property updates use
`ExecuteUpdateAsync(setters => setters.SetProperty(record => record.Properties[key], value))`, which removes the
property when the value is null; unsupported query expressions throw `NotSupportedException`, and
`ITranslationService.Get` returns the key itself when untranslated. No type claims thread safety, and the shared
`IHttpClientService` spaces requests per origin and leaves request, response and body-read cancellation to the caller.

UI values cross as `object` because the package references no UI framework: `IConfigurationArea.Content`
is the `object` value the host puts on screen on its UI thread and disposes with the area,
and the `IPluginIconResolver`
methods return an Avalonia `IImage` that their documentation comments name without the package depending on it.

## Testing & Quality

```sh
dotnet restore SkyCD.SDK.slnx --locked-mode
dotnet format SkyCD.SDK.slnx --verify-no-changes --no-restore --verbosity minimal
dotnet test SkyCD.SDK.slnx --configuration Release --no-restore
dotnet pack src/SkyCD.SDK/SkyCD.SDK.csproj --configuration Release --no-restore --output artifacts -warnaserror
```

The `SDK NuGet` workflow (`.github/workflows/nuget.yml`) runs that sequence in its `pack` job on
`ubuntu-latest` for pull requests, pushes to `main`, and `v*` tags. It installs the .NET SDK version the
workflow pins, which `global.json` selects with `rollForward: latestFeature`. The project enables
`Nullable`, disables `ImplicitUsings`, generates an XML documentation file and commits resolved versions,
and `.editorconfig` keeps style rules at suggestion severity, so the `-warnaserror` pack is the real warning
gate. `tests/SkyCD.SDK.Tests` runs on xUnit.

## Contributing

- Report a bug at <https://github.com/SkyCD/SkyCD.SDK/issues/new> with the SDK version, the operating system and a
  minimal repro; app-level symptoms go to <https://github.com/SkyCD/SkyCD/issues>.
- Fix something: open an issue first if none covers it, then branch from `main` as `<issue>-<short-slug>`.
- Commit messages begin with `[<issue-number>]`, as in `[12] Fix relative UNC path handling`.
- Pull requests target `main`, start with `Fixes #<issue-number>: <issue title>`, and list the commands you ran.
- Before committing, run the two `dotnet format` checks listed in [Testing & Quality](#testing--quality).
- Releasing: bump `Version` on `main`, tag that commit with the matching name such as `v3.0.0-alpha.94`, and let the
  workflow verify the tag against `PackageVersion` before `publish` pushes to GitHub Packages with `--skip-duplicate`.

The SDK references Microsoft.Extensions.Logging.Abstractions for plugin diagnostics and uses the first-party SkyCD.IO.FileSystem package for bounded stream reads. Its public contracts use base class library types; the filesystem package also carries the GirCore dependencies used by its Linux file replacement functionality.

Runtime providers and requirement declarations are available in the separate [SkyCD.Runtime.Environments](https://github.com/SkyCD/SkyCD.Runtime.Environments) package.
