using System;
using System.IO;
using SkyCD.SDK.Capabilities.Indexing;
using SkyCD.SDK.Internal.IO;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Host-provided input for the current gatherer invocation.</summary>
public sealed class MetadataGatheringInput
{
    /// <summary>Source metadata for a file scan.</summary>
    public MediaItem? File { get; init; }

    /// <summary>Bounded file data, available only during the callback.</summary>
    public IMediaSource? FileSource { get; init; }

    /// <summary>Opens a read-only stream over the file for the duration of this callback, if available.</summary>
    /// <remarks>Reads share the callback's source budget. Seeking may be limited by the underlying source.</remarks>
    public Stream? OpenFileStream() => FileSource is { } source
        ? new MetadataInputStream(source, 0, Math.Max(0, source.Length > 0 ? source.Length : File?.Length ?? 0))
        : null;

    /// <summary>Opens a read-only stream over a file range with its own position, if file data is available.</summary>
    /// <remarks>Position zero is the supplied offset. Reads share the callback's source budget.</remarks>
    public Stream? OpenFileStream(long offset, long length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (FileSource is not { } source)
            return null;

        var fileLength = Math.Max(0, source.Length > 0 ? source.Length : File?.Length ?? 0);
        return new MetadataInputStream(source, offset, Math.Min(length, Math.Max(0, fileLength - offset)));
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
