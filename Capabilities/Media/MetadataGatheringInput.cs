using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using IOPath = System.IO.Path;
using SkyCD.SDK.Capabilities.Indexing;
using SkyCD.SDK.Internal.IO;
using SkyCD.SDK.Capabilities.Media.Exceptions;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Host-provided input for the current gatherer invocation.</summary>
public class MetadataGatheringInput : IDisposable
{
    private readonly Lazy<Stream> stream;
    private readonly bool ownsStream;
    private bool disposed;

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

    /// <summary>Creates input that opens a local file for reading on first access.</summary>
    /// <remarks>Dispose the input after the callback to close the file. For a host-managed read budget, supply a stream.</remarks>
    public MetadataGatheringInput(string path)
    {
        var fullPath = IOPath.GetFullPath(path);
        Path = fullPath;
        FileName = IOPath.GetFileName(fullPath);
        stream = new Lazy<Stream>(() => File.OpenRead(fullPath));
        ownsStream = true;
    }

    /// <summary>Creates input with a file name derived from a path and an existing host-owned stream.</summary>
    public MetadataGatheringInput(string path, Stream stream) : this(stream)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        Path = path;
        FileName = IOPath.GetFileName(path);
    }

    /// <summary>Opens the host-owned read-only file stream when first requested.</summary>
    /// <exception cref="MetadataInputStreamUnavailableException">The input supplies no file stream.</exception>
    protected virtual Stream OpenStream() => throw new MetadataInputStreamUnavailableException();

    /// <summary>The source path or URL, when available.</summary>
    public string? Path { get; init; }

    /// <summary>The MIME type available before this gatherer runs.</summary>
    public string? MimeType { get; init; }

    /// <summary>Checks the supplied file name and MIME type against a gatherer's own format rules.</summary>
    public bool MatchesFile(IEnumerable<string> extensions, IEnumerable<string> contentTypes)
    {
        if (FileName is null) return false;

        return extensions.Contains("*", StringComparer.Ordinal) ||
            contentTypes.Contains("*", StringComparer.Ordinal) ||
            extensions.Contains(IOPath.GetExtension(FileName), StringComparer.OrdinalIgnoreCase) ||
            (MimeType is { } mimeType &&
             contentTypes.Contains(mimeType, StringComparer.OrdinalIgnoreCase));
    }

    /// <summary>The file name supplied by the host, or null for a non-file invocation.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the lowercase extension without its leading dot, derived from the supplied file name.</summary>
    /// <remarks>An extensionless file returns an empty string. A non-file invocation returns null.</remarks>
    public string? FileExtension => FileName is { } name
        ? IOPath.GetExtension(name).TrimStart('.').ToLowerInvariant()
        : null;

    /// <summary>An opaque, hashed source group identifier for per-group limits. Never persist or display it.</summary>
    public string? GroupKey { get; init; }

    /// <summary>Gets the shared read-only file stream, opening it on first access when needed.</summary>
    /// <remarks>
    /// Repeated access returns the same stream at its current position. Leave it open for the duration
    /// of the callback. Reads share the callback's source budget, and the underlying source can limit seeking.
    /// </remarks>
    /// <exception cref="MetadataInputStreamUnavailableException">The input supplies no file stream.</exception>
    public Stream Stream
    {
        get
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            return stream.Value;
        }
    }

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

    /// <summary>The kind of media root being gathered, or null for a non-root invocation.</summary>
    public MediaTargetKind? MediaKind { get; init; }

    /// <summary>The catalog name of the media root, when available.</summary>
    public string? Name { get; init; }

    /// <summary>Source facts already known to the host before gathering begins.</summary>
    public IReadOnlyDictionary<string, string?>? Facts { get; init; }

    /// <summary>The persisted configuration for the current gatherer, when supplied by the host.</summary>
    public IReadOnlyDictionary<string, string?>? Settings { get; init; }

    /// <summary>The input being inspected for additional indexing work.</summary>
    public IndexWorkItemRequest? IndexSource { get; init; }

    /// <summary>The queue to which an indexing gatherer may contribute sources.</summary>
    public IIndexWorkItemQueue? IndexQueue { get; init; }

    /// <summary>Optional progress reporter for a file or media-root scan.</summary>
    public IProgress<MediaProgress>? Progress { get; init; }

    /// <summary>Releases a stream opened by the path-only constructor.</summary>
    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases resources owned by the input.</summary>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing && ownsStream && stream.IsValueCreated)
            stream.Value.Dispose();
    }
}
