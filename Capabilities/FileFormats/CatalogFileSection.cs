using System.Text.Json;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>A named catalog-wide section stored alongside entry records.</summary>
/// <param name="Name">The section identifier, such as tagDefinitions.</param>
/// <param name="Value">The section data. The value must remain valid after the reader advances.</param>
public sealed record CatalogFileSection(string Name, JsonElement Value);
