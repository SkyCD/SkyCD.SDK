using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog.Properties;

namespace SkyCD.SDK.Database.Catalog.Processing.Indexing;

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
    public PropertiesCollection Properties { get; init; } = new();
}
