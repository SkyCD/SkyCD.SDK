namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Describes the encoded size of a catalog output.</summary>
/// <param name="SizeBytes">The projected number of bytes.</param>
/// <param name="IsExact">Whether the projection can be used to enforce a byte limit.</param>
public sealed record FileFormatSizeProjection(long SizeBytes, bool IsExact);
