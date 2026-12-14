using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.ArtificialIntelligence;

/// <summary>Service artwork with an optional fallback for consumers that cannot resolve the artwork key.</summary>
/// <param name="ArtworkKey">Optional key that identifies branded artwork.</param>
/// <param name="MonochromePaths">Optional SVG path data to render using the consumer's foreground.</param>
public sealed record AIServiceIcon(string? ArtworkKey, IReadOnlyList<string>? MonochromePaths = null);
