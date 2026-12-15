# SkyCD.SDK

The plugin-authoring contract surface for [SkyCD](https://github.com/SkyCD/SkyCD), the catalog app for
physical and digital media. Reference this package to build a plugin; the host discovers plugins from
assembly metadata and the capability interfaces they implement.

## Install

Configure the SkyCD NuGet feed at https://nuget.pkg.github.com/SkyCD/index.json.
Authenticate with a classic GitHub personal access token with read:packages scope, or
use a GitHub Actions token from a repository with package read access.

    dotnet add package SkyCD.SDK --version 3.0.0-alpha.2

## What is in the package

- **Identity and lifecycle** — `IPluginCapability`, `PluginIdAttribute`, `MinHostVersionAttribute`,
  `MaxHostVersionAttribute`.
- **Capabilities** under `SkyCD.SDK.Capabilities.*` — file formats, media sources, previews and metadata,
  online metadata sources, catalog features and imports, menus, modals, configuration pages, CLI commands
  and capture source factories.
- **Host services** include `ICatalogService` for catalog records and live sources, and
  `IPluginDatabaseService` for plugin-owned collections. Request these services in the plugin constructor.
  Application-scoped collections are available without an open catalog.
- Implement `IMimeTypeRegistryConsumer` to receive `IMimeTypeRegistry` from the host. Call
  `GetMimeTypes()` to read a current snapshot of MIME types and their associated file extensions.
  An extension can belong to more than one MIME type.
- Declare a required installed plugin with `[assembly: RequiredPlugin("plugin.id")]`.
- When one plugin builds on another, implement `IRequiredPluginConsumer` under
  `SkyCD.SDK.Capabilities.Provisioning` through the consumer interface of the provider's contracts
  package. That interface answers `ProviderId`, and `InitializeRequiredPlugin` receives the provider
  plugin's service container as an `IPluginServiceContainer`; resolve the provider's contract from it. The
  host hands over `null` when the provider is missing or disabled.
- AI providers implement `IArtifactIntelligentServicesProvider` to expose configured services.
  Consumers receive `IArtifactIntelligentServicesProvider` through their constructor and call `AskAsync`
  with text, optional instructions, and explicit attachments supported by that service.
- Live sources provide Add to List configuration through `ILiveSource.GetFormFieldsForCreateAsync`.
  Plugins can use the existing remote session types under
  `SkyCD.SDK.Capabilities.Sources.RemoteCatalog` and install an
  `IRemoteCatalogMessageProvider` to localize remote errors.
- The request, result and descriptor models exchanged across those contracts.

The package contains no third-party or host implementation types. Rendering, parsing and persistence stay
behind host services, so a plugin never takes a dependency on Avalonia, SkiaSharp, XmpCore or database
libraries.

Catalog writers may normally use their documented canonical order. When a host sets
`FileFormatWriteRequest.PreserveInputOrder`, writers should serialize rows in the order supplied if the
format supports it; this lets independently written catalog parts retain their source order. The option
defaults to `false` for existing callers.

## Migrating plugin document storage

Use `SkyCD.SDK.Services.IPluginDatabaseService` in the capability constructor for application-wide records.
Use `ICatalogService` and live-source folder registration for data that belongs to a catalog.

Keep the same plugin ID and collection names to read existing application records. No data conversion is required.

## Live-source setup, records, and folder state

Provide an embedded `PluginConfigurationPage` from `GetFormFieldsForCreateAsync` when a source needs extra fields.
The host supplies the chosen folder type, catalog path, and target parent. It accepts the page and saves the folder
before calling `RegisterAsync`. Return null when the standard fields are sufficient.

Inject `ICatalogService` through the capability constructor. Use the token supplied with the folder to upsert and
delete source records. Assign stable IDs to the records and supply their relative catalog path or an authorized
physical file path. Update the source folder configuration by upserting its original folder ID with the changed
properties. A property with a null value is removed.

Declare protected folder property names with `IHasSecretProperties`. The host protects those properties when it
persists them and supplies their values when it registers the folder. Keep credentials out of logs, display labels,
and ordinary catalog records.

## Minimal plugin

```csharp
using SkyCD.SDK.Attributes;
using SkyCD.SDK.Capabilities.Configuration;

[assembly: PluginId("com.example.myplugin")]
[assembly: MinHostVersion("3.0.0")]

public sealed class MyPlugin : IPluginConfigurationCapability
{
    // Implement the capability interfaces the host should discover.
}
```

Build the assembly and place it in its own folder under the host's `Plugins` directory. Plugin identity,
version and capabilities come from assembly metadata — there is no manifest file.

## Plugin diagnostics

Declare a public capability constructor that takes `SkyCD.SDK.Capabilities.Logging.ILogger`.
SkyCD supplies a logger scoped to the discovered plugin ID and can supply other supported
services through the same constructor. Use a type alias such as
`using PluginLogger = SkyCD.SDK.Capabilities.Logging.ILogger;` if the project also uses
`Microsoft.Extensions.Logging.ILogger`.

To migrate from `InitializeLogger`, remove the `IPluginLoggerConsumer` implementation
and store the constructor argument in a readonly field. Supply a test logger when
constructing the capability directly. Set the plugin's minimum host version to the
first host release that supplies this constructor service. Plugins built against the
legacy callback contract must migrate and be rebuilt before use with this SDK.

Numeric levels match `--log-level`: 0 None, 1 Critical, 2 Error, 3 Warning,
4 Information, 5 Debug, and 6 Trace. Read `MinimumLevel` for the host's threshold, and call
`IsEnabled(PluginLogLevel.Debug)` before building expensive diagnostic messages.
Use `Log` to report progress and recoverable failures without exposing credentials,
catalog contents, or sensitive paths.

## Compatibility

Every plugin declares a minimum host version; an incompatible plugin is skipped instead of crashing the
host. Contract changes follow the SemVer rules in the
[SDK versioning policy](https://github.com/SkyCD/SkyCD/blob/main/docs/plugins/sdk-versioning-policy.md).

Authoring guides: <https://github.com/SkyCD/SkyCD/tree/main/docs/plugins>

## Releasing

Bump the project version on main for each release (3.0.0-alpha.1, 3.0.0-alpha.2,
and so on). Push a matching tag such as v3.0.0-alpha.3 for that commit. GitHub
Actions verifies the tag and publishes the package to GitHub Packages.

## License

BSD-2-Clause

### Opening a contributed Options page

In SDK 3.0.0-alpha.68, request `SkyCD.SDK.Services.IUserConfigurationService` in your capability
constructor and call `OpenPageAsync` with the ID of a page your plugin contributes through
`IPluginConfigurationCapability`. Replace any `IOptionsNavigationConsumer` implementation with
the constructor dependency and rebuild your plugin.

## Plugin attributes

All plugin attributes are in [`SkyCD.SDK.Attributes`](Attributes).

Starting with SDK 3.0.0-alpha.74, `PluginId`, `RequiredPlugin`, `MinHostVersion`, and
`MaxHostVersion` use the `SkyCD.SDK.Attributes` namespace. Update imports and fully
qualified type names, then rebuild against the new SDK. Hosts that load older
plugin binaries need to recognize the previous `SkyCD.SDK.Lifecycle` attribute
names as well.

Apply `[NamedService("service_name")]` to a service class. The service is available
to required-plugin consumers through `provider.GetService("service_name")`,
which returns the service instance as an object.

## Metadata migration in 3.0.0-alpha.79

Online gatherers receive a `MetadataTarget`, properties, and a `MetadataGatheringInput`
through `IMetadataGatherer`. Use `MetadataTarget.MatchesHost` and
`MetadataTarget.IsAbsoluteHttpUrl` for URL checks. The host owns the orchestration
that invokes the enabled gatherers and combines their results.

Read description inputs through `ICatalogService` and the catalog record's properties.
Use `KnownPropertyKeys.PreferredName` and `KnownPropertyKeys.Tags` for the
catalog fields previously exposed by `MetadataPropertyNames`. Connectors that
provide a TLS editor own their settings model.
