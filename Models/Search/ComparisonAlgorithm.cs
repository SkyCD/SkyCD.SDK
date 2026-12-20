namespace SkyCD.SDK.Models.Search;

/// <summary>
/// Hash algorithm used for duplicate/unique comparison.
/// Never mixes different algorithms; each value is only compared against itself.
/// </summary>
public enum ComparisonAlgorithm
{
    /// <summary>Matches none.</summary>
    None,
    /// <summary>Matches sha256.</summary>
    Sha256,
    /// <summary>Matches crc32.</summary>
    Crc32
}
