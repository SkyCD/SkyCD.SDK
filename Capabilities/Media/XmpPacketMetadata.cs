using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Portable keywords, description and rating read from an XMP packet.</summary>
/// <param name="Keywords">Keywords in packet order.</param>
/// <param name="Comment">The default description or user comment.</param>
/// <param name="Rating">The stored rating. Microsoft Photo ratings use a 0–99 scale.</param>
public sealed record XmpPacketMetadata(IReadOnlyList<string> Keywords, string? Comment, int? Rating);
