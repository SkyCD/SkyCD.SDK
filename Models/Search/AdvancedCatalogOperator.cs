namespace SkyCD.SDK.Models.Search;

/// <summary>Supported advanced catalog operator values.</summary>
public enum AdvancedCatalogOperator
{
    /// <summary>Matches contains.</summary>
    Contains,
    /// <summary>Matches equals.</summary>
    Equals,
    /// <summary>Matches not equals.</summary>
    NotEquals,
    /// <summary>Matches starts with.</summary>
    StartsWith,
    /// <summary>Matches ends with.</summary>
    EndsWith,
    /// <summary>Matches greater than.</summary>
    GreaterThan,
    /// <summary>Matches greater than or equal.</summary>
    GreaterThanOrEqual,
    /// <summary>Matches less than.</summary>
    LessThan,
    /// <summary>Matches less than or equal.</summary>
    LessThanOrEqual,
    /// <summary>Matches one of.</summary>
    OneOf,
    /// <summary>Matches is missing.</summary>
    IsMissing,
    /// <summary>Matches is present.</summary>
    IsPresent
}
