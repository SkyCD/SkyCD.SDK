using System;
using System.Collections.Generic;
using System.IO;
using SkyCD.SDK.Capabilities.Indexing;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Host-provided input for the current gatherer invocation.</summary>
public sealed class MetadataGatheringInput
{
    /// <summary>Source metadata for a file scan.</summary>
    public MediaItem? File { get; init; }

    /// <summary>Gets the shared read-only file stream for this callback, if file data is available.</summary>
    /// <remarks>
    /// Repeated access returns the same stream at its current position. Leave it open for the duration
    /// of the callback. Reads share the callback's source budget, and the underlying source can limit seeking.
    /// </remarks>
    public Stream? Stream { get; init; }

    /// <summary>
    /// Host-supplied factory for read-only file ranges with independent positions and a shared read budget.
    /// </summary>
    public Func<long, long, Stream>? FileRangeFactory { private get; init; }

    /// <summary>Opens a read-only range starting at the supplied offset, if available.</summary>
    /// <remarks>Dispose the returned range stream before the callback completes.</remarks>
    public Stream? OpenFileStream(long offset, long length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        return FileRangeFactory?.Invoke(offset, length);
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
