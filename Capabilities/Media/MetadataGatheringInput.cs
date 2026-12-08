using System;
using System.IO;
using SkyCD.SDK.Capabilities.Indexing;
using SkyCD.SDK.Internal.IO;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Host-provided input for the current gatherer invocation.</summary>
public class MetadataGatheringInput
{
    private readonly Lazy<Stream> stream;

    /// <summary>Creates input for a gathering callback.</summary>
    public MetadataGatheringInput()
    {
        stream = new Lazy<Stream>(() => OpenStream() ?? throw new MetadataInputStreamUnavailableException());
    }

    /// <summary>Creates input with an existing host-owned, read-only stream.</summary>
    public MetadataGatheringInput(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        this.stream = new Lazy<Stream>(stream);
    }

    /// <summary>Opens the host-owned read-only file stream when first requested.</summary>
    /// <exception cref="MetadataInputStreamUnavailableException">The input supplies no file stream.</exception>
    protected virtual Stream OpenStream() => throw new MetadataInputStreamUnavailableException();

    /// <summary>The file name supplied by the host, or null for a non-file invocation.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the lowercase extension without its leading dot, derived from the supplied file name.</summary>
    /// <remarks>An extensionless file returns an empty string. A non-file invocation returns null.</remarks>
    public string? FileExtension => FileName is { } name
        ? Path.GetExtension(name).TrimStart('.').ToLowerInvariant()
        : null;

    /// <summary>An opaque, hashed source group identifier for per-group limits. Never persist or display it.</summary>
    public string? GroupKey { get; init; }

    /// <summary>Gets the shared read-only file stream, opening it on first access when needed.</summary>
    /// <remarks>
    /// Repeated access returns the same stream at its current position. Leave it open for the duration
    /// of the callback. Reads share the callback's source budget, and the underlying source can limit seeking.
    /// </remarks>
    /// <exception cref="MetadataInputStreamUnavailableException">The input supplies no file stream.</exception>
    public Stream Stream => stream.Value;

    /// <summary>Opens a read-only range starting at the supplied offset.</summary>
    /// <remarks>
    /// Range reads share the same source budget. On a seekable source, the range preserves the shared
    /// stream's position. On a forward-only source, offset zero reads from the current position and
    /// advances it. Use the shared stream and its ranges sequentially within the callback.
    /// </remarks>
    /// <exception cref="ForwardOnlyFileRangeException">The source is forward-only and the offset is nonzero.</exception>
    public Stream OpenFileStream(long offset, long length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        var source = Stream;

        if (source.CanSeek)
            return new FileRangeStream(source, offset, Math.Min(length, Math.Max(0, source.Length - offset)));

        if (offset != 0)
            throw new ForwardOnlyFileRangeException();

        return new FileRangeStream(source, 0, length);
    }

    /// <summary>The original media root and its typed source facts.</summary>
    public MediaTarget? MediaRoot { get; init; }

    /// <summary>The input being inspected for additional indexing work.</summary>
    public IndexWorkItemRequest? IndexSource { get; init; }

    /// <summary>The queue to which an indexing gatherer may contribute sources.</summary>
    public IIndexWorkItemQueue? IndexQueue { get; init; }

    /// <summary>Optional progress reporter for a file or media-root scan.</summary>
    public IProgress<MediaProgress>? Progress { get; init; }
}
