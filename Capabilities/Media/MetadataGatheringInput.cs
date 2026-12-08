using System;
using System.IO;
using System.Threading;
using SkyCD.SDK.Capabilities.Indexing;
using SkyCD.SDK.Internal.IO;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Host-provided input for the current gatherer invocation.</summary>
public sealed class MetadataGatheringInput
{
    private MetadataInputStream? stream;

    /// <summary>Source metadata for a file scan.</summary>
    public MediaItem? File { get; init; }

    /// <summary>Bounded file data, available only during the callback.</summary>
    public IMediaSource? FileSource { get; init; }

    /// <summary>Gets the shared read-only file stream for this callback, if file data is available.</summary>
    /// <remarks>
    /// Repeated access returns the same stream at its current position. Leave it open for the duration
    /// of the callback. Reads share the callback's source budget, and the underlying source can limit seeking.
    /// </remarks>
    public Stream? Stream => FileSource is { } source
        ? LazyInitializer.EnsureInitialized(ref stream, () => new MetadataInputStream(source, 0, GetFileLength(source)))
        : null;

    /// <summary>Opens a read-only stream over a file range with its own position, if file data is available.</summary>
    /// <remarks>Position zero is the supplied offset. Reads share the callback's source budget.</remarks>
    public Stream? OpenFileStream(long offset, long length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (FileSource is not { } source)
            return null;

        var fileLength = GetFileLength(source);
        return new MetadataInputStream(source, offset, Math.Min(length, Math.Max(0, fileLength - offset)));
    }

    private long GetFileLength(IMediaSource source) => Math.Max(0, source.Length > 0 ? source.Length : File?.Length ?? 0);

    /// <summary>The original media root and its typed source facts.</summary>
    public MediaTarget? MediaRoot { get; init; }

    /// <summary>The input being inspected for additional indexing work.</summary>
    public IndexWorkItemRequest? IndexSource { get; init; }

    /// <summary>The queue to which an indexing gatherer may contribute sources.</summary>
    public IIndexWorkItemQueue? IndexQueue { get; init; }

    /// <summary>Optional progress reporter for a file or media-root scan.</summary>
    public IProgress<MediaProgress>? Progress { get; init; }
}
