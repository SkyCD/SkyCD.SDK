using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Indexing;

/// <summary>
/// One extra source a plugin adds to the host indexing sequence. The open factory must return a new
/// readable stream; the host owns and disposes every stream it opens.
/// </summary>
public sealed record IndexWorkItem(
    string Name,
    long SizeBytes,
    Func<CancellationToken, Task<Stream>> OpenSource,
    DateTimeOffset? ModifiedUtc = null)
{
    /// <summary>Properties already known about the contributed item.</summary>
    public IReadOnlyDictionary<string, object> Properties { get; init; } = ReadOnlyDictionary<string, object>.Empty;
}
