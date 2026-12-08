using System;
using SkyCD.SDK.Capabilities.Indexing;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Host-provided input for the current gatherer invocation.</summary>
public sealed class MetadataGatheringInput
{
    /// <summary>Source metadata for a file scan.</summary>
    public MediaItem? File { get; init; }

    /// <summary>Bounded file data, available only during the callback.</summary>
    public IMediaSource? FileSource { get; init; }

    /// <summary>The original media root and its typed source facts.</summary>
    public MediaTarget? MediaRoot { get; init; }

    /// <summary>The input being inspected for additional indexing work.</summary>
    public IndexWorkItemRequest? IndexSource { get; init; }

    /// <summary>The queue to which an indexing gatherer may contribute sources.</summary>
    public IIndexWorkItemQueue? IndexQueue { get; init; }

    /// <summary>Optional progress reporter for a file or media-root scan.</summary>
    public IProgress<MediaProgress>? Progress { get; init; }
}
