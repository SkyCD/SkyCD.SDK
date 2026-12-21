using System;
using SkyCD.SDK.Catalog.Contributions.Columns;

namespace SkyCD.SDK.Catalog.Contributions.Columns.Exceptions;

/// <summary>A catalog details column does not support the requested comparison.</summary>
public sealed class UnsupportedCatalogComparisonException : NotSupportedException
{
    /// <summary>Creates an exception for the specified unsupported comparison method.</summary>
    public UnsupportedCatalogComparisonException(CatalogComparisonMethod comparisonMethod)
        : base($"The catalog column does not support the '{comparisonMethod}' comparison.")
    {
    }
}
