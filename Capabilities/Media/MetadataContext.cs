using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Input shared by metadata gatherers.</summary>
public abstract record MetadataContext
{
    /// <summary>Properties this gatherer may add, update, or remove for later gatherers in the pass.</summary>
    public IDictionary<string, string> Properties { get; init; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
}
