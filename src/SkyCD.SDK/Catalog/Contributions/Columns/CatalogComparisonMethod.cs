namespace SkyCD.SDK.Catalog.Contributions.Columns;

/// <summary>Comparison methods supported by catalog search filters.</summary>
public enum CatalogComparisonMethod
{
    /// <summary>Contains the search text.</summary>
    Contains,
    /// <summary>Equals the search term.</summary>
    Equals,
    /// <summary>Differs from the search term.</summary>
    NotEquals,
    /// <summary>Starts with the search text.</summary>
    StartsWith,
    /// <summary>Ends with the search text.</summary>
    EndsWith,
    /// <summary>Is greater than the search term.</summary>
    GreaterThan,
    /// <summary>Is greater than or equal to the search term.</summary>
    GreaterThanOrEqual,
    /// <summary>Is less than the search term.</summary>
    LessThan,
    /// <summary>Is less than or equal to the search term.</summary>
    LessThanOrEqual,
    /// <summary>Has no value.</summary>
    IsMissing,
    /// <summary>Has a value.</summary>
    IsPresent
}
