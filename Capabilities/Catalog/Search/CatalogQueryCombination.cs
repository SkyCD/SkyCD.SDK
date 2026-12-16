using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SkyCD.SDK.Capabilities.Catalog.Search;

/// <summary>How to combine conditions in a query group.</summary>
public enum CatalogQueryCombination
{
    /// <summary>All,</summary>
    All,
    /// <summary>Any</summary>
    Any
}
