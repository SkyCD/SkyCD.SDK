namespace SkyCD.SDK.Capabilities.Media;

/// <summary>
/// Facts about one source whose metadata is read through the operating system instead of its bytes.
/// Windows property stores, NTFS alternate data streams and extended attributes are addressed by path,
/// which <see cref="MediaItem"/> and the file stream deliberately do not expose. The path is
/// supplied only while the source is available locally and must never be persisted or shown to the user.
/// </summary>
public sealed record LocalMediaContext(string Path, string Extension, string? ContentType, long Length) : MetadataContext;
