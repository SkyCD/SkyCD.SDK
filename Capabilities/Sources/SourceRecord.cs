using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>A generic source entry carrying nonsecret catalog data with an optional physical file.</summary>
/// <param name="Id">Stable plugin-assigned record identifier used for host deduplication.</param>
/// <param name="FolderSegments">Relative folder names the host must validate beneath the selected virtual parent.</param>
/// <param name="Name">Display name of the entry.</param>
/// <param name="FilePath">Optional file path the host must validate physically remains under the import destination folder.</param>
/// <param name="Properties">Nonsecret metadata keyed by property name.</param>
public sealed record SourceRecord(
    string Id,
    IReadOnlyList<string> FolderSegments,
    string Name,
    string? FilePath,
    IReadOnlyDictionary<string, string> Properties);
