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
- **Host services** a plugin calls back into — `ICatalogApi`, `IHostCommandApi`, `IHostDialogService`,
  `IPluginDataStorage`, `IOAuthService`, `ILocationApi`, `IDescriptionEntryFactsApi` and their
  `*Consumer` initialization hooks. Accept `IPluginDataStorage` in a public capability constructor.
  Constructor injection provides application-scoped storage, which is available with no catalog open.
  Mark an `IPluginDataStorage` constructor parameter with `[CatalogStorage]` to use the open catalog.
- Implement `IMimeTypeRegistryConsumer` to receive `IMimeTypeRegistry` from the host. Call
  `GetMimeTypes()` to read a current snapshot of MIME types and their associated file extensions.
  An extension can belong to more than one MIME type.
- Declare a required installed plugin with `[assembly: RequiredPlugin("plugin.id")]`.
- When one plugin builds on another, implement `IRequiredPluginConsumer` under
  `SkyCD.SDK.Capabilities.Provisioning` through the consumer interface of the provider's contracts
  package. That interface answers `ProviderId`, and `InitializeRequiredPlugin` receives the provider
  plugin's service container as an `IPluginServiceContainer`; resolve the provider's contract from it. The
  host hands over `null` when the provider is missing or disabled.
- AI providers can implement `IAiTextGenerationCapability` to expose configured agents or models
  for plain-text tasks. Other plugins can implement `IAiTextGenerationConsumer` to choose a target
  through the host and submit separate instructions and input.
- For multimodal requests, providers implement `IAiGenerationCapability` and consumers implement
  `IAiGenerationConsumer`. Each target advertises its supported input and output MIME types.
- Remote catalog connectors implement `IRemoteCatalogConnectorProvider` under
  `SkyCD.SDK.Capabilities.Sources.RemoteCatalog`. The shared contract types (`RemoteLocation`,
  `RemoteCredentials`, `RemoteEntry`, sessions and exceptions) live alongside it, and the provider can
  install an `IRemoteCatalogMessageProvider` on `RemoteCatalogMessages.Provider` to localize messages.
- Connectors that supply their own connection form implement `IRemoteConnectionUiCapability`. The
  context exposes the TLS draft settings and, when available, the `IRemoteConnectionEndpoint` the user
  is editing.
  Requests pass ordered text and binary parts, such as a question and an image, using `AiContent`.
- The request, result and descriptor models exchanged across those contracts.

The package contains no third-party or host implementation types. Rendering, parsing and persistence stay
behind host services, so a plugin never takes a dependency on Avalonia, SkiaSharp, XmpCore or database
libraries.

Catalog writers may normally use their documented canonical order. When a host sets
`FileFormatWriteRequest.PreserveInputOrder`, writers should serialize rows in the order supplied if the
format supports it; this lets independently written catalog parts retain their source order. The option
defaults to `false` for existing callers.

## Migrating application settings storage to alpha.31

Replace `IPluginAppStorageApi` with `IPluginDataStorage` from
`SkyCD.SDK.Capabilities.Storage`. Remove the `IPluginAppStorageConsumer` implementation and
its `InitializeAppStorage` method. Accept `IPluginDataStorage` in the public capability
constructor and retain it or open a collection there. Rebuild the plugin against the updated
SDK and use a host that supports settings storage injection.

Keep the same plugin ID and collection names to read existing records. The rename needs no
data conversion. Settings storage remains available with no catalog open. For records that belong to a single catalog, use an `IPluginDataStorage` constructor parameter
marked with `[CatalogStorage]`. Rebuild catalog storage consumers against alpha.47 or newer.

## Source setup, records and folder state in alpha.35

Source factories may implement `ISourceFactorySetupCapability` to replace capture fields and frame
preview with an embedded `PluginConfigurationPage`. The host supplies the catalog and parent in
`SourceSetupContext`, accepts the page before saving, and passes its nonsecret settings through
`SourceDraft.Settings`. Dispose cancels pending setup and preview work. Existing capture providers
continue to use the original flow and constructors.

Accept `ISourceRecordImporter` from `SkyCD.SDK.Services` in the plugin's public constructor, like
`IPluginIconResolver`. Call `ImportAsync` with stable record IDs, relative folder segments, optional
physical files, and nonsecret metadata in `SourceRecordImport`. Its expected catalog path prevents
importing into a different catalog after a switch. Hosts validate every path, reject destination
escapes, and deduplicate records without replacing manual corrections. `CatalogPath` is null when
no writable catalog is available.

Use `ISourceRecordImporter.ReadFoldersAsync(catalogPath, cancellationToken)` to read only host-owned
source state folders, not ordinary folders. `SourceFolderState` (in `SkyCD.SDK.Capabilities.Sources`)
contains `SourceId`, nullable `CatalogParentId`, `Name` and `IReadOnlyDictionary<string, string> Properties`.
Call `SaveFolderAsync(catalogPath, folder, cancellationToken)` to create or update this state as ordinary
entry properties. Saving replaces the supplied folder's complete custom-property state while retaining
host source identity; empty `Properties` clears configuration without deleting imported content.
Both operations validate the expected catalog path to guard against catalog switches.

Declare secret property names through the existing `IHasSecretProperties` contract. The host handles
protection transparently using protected catalog properties; no separate secret API or SDK encryption
is needed. Locked encrypted fields must fail closed: reads fail rather than returning ciphertext,
empty values or partial configuration. Writes requiring unavailable protection must also fail, never
fall back to plaintext. Keep credentials out of `SourceDraft.Settings`, logs and display labels.

## Minimal plugin

```csharp
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Lifecycle;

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
