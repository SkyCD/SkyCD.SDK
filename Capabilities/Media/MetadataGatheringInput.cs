using System;
using System.Collections.Generic;
using System.IO;
using SkyCD.SDK.Capabilities.Indexing;
using SkyCD.SDK.Internal.IO;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Host-provided input for the current gatherer invocation.</summary>
public sealed class MetadataGatheringInput
{
    private readonly Lazy<Stream>? stream;

    /// <summary>Creates input for an invocation without file data.</summary>
    public MetadataGatheringInput()
    {
    }

    /// <summary>Creates input that opens a host-owned, read-only stream on first access.</summary>
    public MetadataGatheringInput(Func<Stream> openStream)
    {
        ArgumentNullException.ThrowIfNull(openStream);
        stream = new Lazy<Stream>(() => openStream() ?? throw new MetadataInputStreamUnavailableException());
    }

    /// <summary>Source metadata for a file scan.</summary>
    public MediaItem? File { get; init; }

    /// <summary>Opens the shared read-only file stream on first access.</summary>
    /// <remarks>
    /// Repeated access returns the same stream at its current position. Leave it open for the duration
    /// of the callback. Reads share the callback's source budget, and the underlying source can limit seeking.
    /// </remarks>
    /// <exception cref="MetadataInputStreamUnavailableException">The input supplies no file stream.</exception>
    public Stream Stream => stream?.Value ?? throw new MetadataInputStreamUnavailableException();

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

    /// <summary>
    /// Optional file schema fields requested by the host, such as a preview image requested on demand.
    /// A null value leaves field selection to the normal gathering policy.
    /// </summary>
    public IReadOnlySet<string>? RequestedFields { get; init; }

    /// <summary>The original media root and its typed source facts.</summary>
    public MediaTarget? MediaRoot { get; init; }

    /// <summary>The input being inspected for additional indexing work.</summary>
    public IndexWorkItemRequest? IndexSource { get; init; }

    /// <summary>The queue to which an indexing gatherer may contribute sources.</summary>
    public IIndexWorkItemQueue? IndexQueue { get; init; }

    /// <summary>Optional progress reporter for a file or media-root scan.</summary>
    public IProgress<MediaProgress>? Progress { get; init; }
}
