using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Host-owned source folder configuration persisted as ordinary catalog entry properties.</summary>
/// <param name="SourceId">Stable source identity retained by the host independently of custom properties.</param>
/// <param name="CatalogParentId">Virtual parent identifier, or null for the catalog root.</param>
/// <param name="Name">Display name of the source state folder.</param>
/// <param name="Properties">
/// Complete custom-property state, replacing previously saved values. Empty state clears configuration,
/// not imported content. Secret property names are declared through
/// <see cref="SkyCD.SDK.Capabilities.IHasSecretProperties"/> and protected transparently by the host.
/// </param>
public sealed record SourceFolderState(
    string SourceId,
    string? CatalogParentId,
    string Name,
    IReadOnlyDictionary<string, string> Properties);
