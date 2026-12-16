using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SkyCD.SDK.Capabilities.Catalog.Search;

/// <summary>
/// Hash algorithm used for duplicate/unique comparison.
/// Never mixes different algorithms; each value is only compared against itself.
/// </summary>
public enum ComparisonAlgorithm
{
    /// <summary>None,</summary>
    None,
    /// <summary>Sha256,</summary>
    Sha256,
    /// <summary>Crc32</summary>
    Crc32
}
