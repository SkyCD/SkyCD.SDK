using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Input shared by metadata gatherers.</summary>
public abstract record MetadataContext
{
    /// <summary>Properties known before this gatherer runs, including facts collected by earlier gatherers.</summary>
    public IReadOnlyDictionary<string, string>? Properties { get; init; }
}
