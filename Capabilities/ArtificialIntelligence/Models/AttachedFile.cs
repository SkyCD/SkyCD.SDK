using System;

namespace SkyCD.SDK.Capabilities.ArtificialIntelligence;

/// <summary>Explicitly supplied data identified by a MIME type.</summary>
/// <param name="MediaType">The concrete MIME type of the bytes.</param>
/// <param name="Data">The bytes, kept unchanged by the caller until the request finishes.</param>
/// <param name="Name">An optional display filename.</param>
public sealed record AttachedFile(string MediaType, ReadOnlyMemory<byte> Data, string? Name = null);
