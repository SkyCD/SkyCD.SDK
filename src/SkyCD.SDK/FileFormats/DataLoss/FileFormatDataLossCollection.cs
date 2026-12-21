using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SkyCD.SDK.FileFormats.DataLoss;

/// <summary>
/// Accumulates the number of affected values or records by standard category or custom reason.
/// The collection retains one count per distinct reason, regardless of how often the reason is added.
/// </summary>
public sealed class FileFormatDataLossCollection : IReadOnlyCollection<KeyValuePair<object, long>>
{
    private readonly Dictionary<FileFormatDataLossCategories, long> categories = new();
    private readonly Dictionary<string, long> customReasons = new(StringComparer.Ordinal);

    /// <summary>Gets the number of assessed reasons, including reasons explicitly assessed with zero loss.</summary>
    public int Count => categories.Count + customReasons.Count;

    /// <summary>Gets whether any reason has a positive loss or compatibility-warning count.</summary>
    public bool HasLoss => categories.Values.Any(count => count > 0) || customReasons.Values.Any(count => count > 0);

    /// <summary>Gets the accumulated count for the specified standard category.</summary>
    public long this[FileFormatDataLossCategories category] => categories[category];

    /// <summary>Gets the accumulated count for the specified custom reason.</summary>
    public long this[string reason] => customReasons[reason];

    /// <summary>Adds affected values or records to a standard category.</summary>
    /// <remarks>A zero count acknowledges that the category was assessed and no loss was found.
    /// Hosts should display only reasons with a positive count.</remarks>
    /// <param name="category">The type of loss.</param>
    /// <param name="count">The number of newly reported affected values or records.</param>
    public void Add(FileFormatDataLossCategories category, long count = 1)
    {
        if (!Enum.IsDefined(category))
        {
            throw new ArgumentOutOfRangeException(nameof(category));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(count);
        categories[category] = checked(categories.GetValueOrDefault(category) + count);
    }

    /// <summary>Adds affected values or records for a format-specific reason.</summary>
    /// <param name="reason">A display-ready, localized reason for data loss or a compatibility warning, shared by affected values or records.</param>
    /// <param name="count">The number of newly reported affected values or records.</param>
    /// <remarks>Reuse the same reason string for repeated losses. Reasons are compared using ordinal equality.</remarks>
    public void Add(string reason, long count = 1)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        customReasons[reason] = checked(customReasons.GetValueOrDefault(reason) + count);
    }

    /// <summary>Accumulates counts from another assessment.</summary>
    public void AddRange(FileFormatDataLossCollection other)
    {
        ArgumentNullException.ThrowIfNull(other);

        foreach (var (category, count) in other.categories)
        {
            _ = checked(categories.GetValueOrDefault(category) + count);
        }

        foreach (var (reason, count) in other.customReasons)
        {
            _ = checked(customReasons.GetValueOrDefault(reason) + count);
        }

        foreach (var (category, count) in other.categories)
        {
            Add(category, count);
        }

        foreach (var (reason, count) in other.customReasons)
        {
            Add(reason, count);
        }
    }

    /// <summary>Gets whether the standard category has been assessed, even if its count is zero.</summary>
    public bool ContainsKey(FileFormatDataLossCategories category) => categories.ContainsKey(category);

    /// <summary>Gets whether the custom reason has been assessed, even if its count is zero.</summary>
    public bool ContainsKey(string reason) => customReasons.ContainsKey(reason);

    /// <summary>Tries to retrieve the count for the standard category.</summary>
    public bool TryGetValue(FileFormatDataLossCategories category, out long count) => categories.TryGetValue(category, out count);

    /// <summary>Tries to retrieve the count for the custom reason.</summary>
    public bool TryGetValue(string reason, out long count) => customReasons.TryGetValue(reason, out count);

    /// <summary>Enumerates standard enum categories and custom string reasons together with their counts.</summary>
    public IEnumerator<KeyValuePair<object, long>> GetEnumerator()
    {
        foreach (var (category, count) in categories)
        {
            yield return new(category, count);
        }

        foreach (var (reason, count) in customReasons)
        {
            yield return new(reason, count);
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
