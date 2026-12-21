[![License](https://img.shields.io/github/license/SkyCD/SkyCD.SDK?style=flat-square&label=license&color=blue&logo=opensourceinitiative&logoColor=white)](https://github.com/SkyCD/SkyCD.SDK/blob/main/LICENSE)
[![Release](https://img.shields.io/github/v/tag/SkyCD/SkyCD.SDK?style=flat-square&sort=semver&logo=github&logoColor=white&label=release&color=brightgreen)](https://github.com/SkyCD/SkyCD.SDK/releases)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.SDK/nuget.yml?style=flat-square&branch=main&logo=github&logoColor=white&label=build)](https://github.com/SkyCD/SkyCD.SDK/actions/workflows/nuget.yml?branch=main)
[![NuGet downloads](https://img.shields.io/nuget/dt/SkyCD.SDK?style=flat-square&logo=nuget&logoColor=white&label=NuGet%20downloads)](https://www.nuget.org/packages/SkyCD.SDK)
[![.NET](https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2FSkyCD%2FSkyCD.SDK%2Fmain%2Fsrc%2FSkyCD.SDK%2FSkyCD.SDK.csproj&query=%2F%2FTargetFramework%5B1%5D&label=.NET&color=512BD4&logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/core/versions/)

# SkyCD.SDK

SkyCD catalogs physical and digital media collections, and plugins are the add-ins that give it new file formats,
online sources, menu entries and settings pages. This package holds the interfaces a plugin implements and the data
shapes the program and the plugin pass back and forth, together with shared helpers for those contracts.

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
dotnet add package SkyCD.SDK --version 3.0.0-alpha.122
```

### From source

Clone `https://github.com/SkyCD/SkyCD.SDK`, then restore and build the project files directly using the .NET SDK that
`global.json` pins; the solution separates the SDK project in `src/SkyCD.SDK` from its tests in `tests/SkyCD.SDK.Tests`.

```sh
dotnet restore SkyCD.SDK.slnx --locked-mode
dotnet pack src/SkyCD.SDK/SkyCD.SDK.csproj --configuration Release --no-restore --output artifacts
dotnet nuget add source "$PWD/artifacts" --name skycd-sdk-local
```

## Plugin development

- [Getting started](docs/plugin-authoring.md) explains how to write a plugin, access host services, store data,
  contribute catalog sources, work with scanning and file formats, and integrate with the UI.
- [Capability and service reference](docs/capability-reference.md) helps you find the interface for a particular feature.
- [SDK versioning policy](https://github.com/SkyCD/SkyCD/blob/main/docs/plugins/sdk-versioning-policy.md) describes compatibility.
- [SkyCD plugin documentation](https://github.com/SkyCD/SkyCD/tree/main/docs/plugins) covers host-specific integration.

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
- Before committing, run the `dotnet format` check listed in [Testing & Quality](#testing--quality).
- Releasing: bump `Version` on `main`, tag that commit with the matching name such as `v3.0.0-alpha.94`, and let the
  workflow verify the tag against `PackageVersion` before `publish` pushes to GitHub Packages with `--skip-duplicate`.

The SDK references Microsoft.Extensions.Logging.Abstractions for plugin diagnostics and uses the first-party SkyCD.IO.FileSystem package for bounded stream reads, path manipulation and temporary file and directory leases. Its public contracts use base class library types; the filesystem package also carries the GirCore dependencies used by its Linux file replacement functionality.

Runtime providers and requirement declarations are available in the separate [SkyCD.Runtime.Environments](https://github.com/SkyCD/SkyCD.Runtime.Environments) package.
