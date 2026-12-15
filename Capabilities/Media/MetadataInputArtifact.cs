using System;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>A cached artifact available to a metadata gatherer.</summary>
/// <param name="ContentType">The artifact's media type.</param>
/// <param name="Data">The bytes available to the gatherer during the request.</param>
public sealed record MetadataInputArtifact(string ContentType, ReadOnlyMemory<byte> Data);
