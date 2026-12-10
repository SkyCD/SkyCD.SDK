using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SkyCD.SDK.Capabilities.Properties;

/// <summary>A mutable property bag with optional metadata merge rules for indexer assignments.</summary>
/// <param name="collecting">Enables metadata merge rules for property writes.</param>
public sealed class PropertiesCollection(bool collecting)
    : IDictionary<string, object?>, IReadOnlyDictionary<string, object?>
{
    private const int MaxCommentLength = 2000;
    private const int MaxTagLength = 128;
    private const int MaxTagCount = 64;
    private readonly Dictionary<string, object?> values = new(StringComparer.Ordinal);

    /// <summary>Whether indexer assignments merge metadata candidates.</summary>
    public bool IsCollecting { get; } = collecting;

    /// <summary>Creates a property bag for ordinary editing.</summary>
    public PropertiesCollection() : this(false)
    {
    }

    /// <inheritdoc cref="IDictionary{TKey,TValue}.this"/>
    public object? this[string key]
    {
        get => values[key];
        set
        {
            if (!IsCollecting)
            {
                values[key] = value;
                return;
            }

            values.TryGetValue(key, out var previous);
            var candidate = CollectPropertyValue(key, previous, value);

            if (candidate is not null)
            {
                values[key] = candidate;
            }
        }
    }

    /// <inheritdoc cref="IDictionary{TKey,TValue}.Keys"/>
    public ICollection<string> Keys => values.Keys;

    /// <inheritdoc cref="IDictionary{TKey,TValue}.Values"/>
    public ICollection<object?> Values => values.Values;

    IEnumerable<string> IReadOnlyDictionary<string, object?>.Keys => Keys;
    IEnumerable<object?> IReadOnlyDictionary<string, object?>.Values => Values;

    /// <inheritdoc cref="ICollection{T}.Count"/>
    public int Count => values.Count;

    bool ICollection<KeyValuePair<string, object?>>.IsReadOnly => false;

    /// <summary>Adds a new property. In collecting mode, applies the same rules as the indexer.</summary>
    public void Add(string key, object? value)
    {
        if (!IsCollecting || values.ContainsKey(key))
        {
            values.Add(key, value);
            return;
        }

        this[key] = value;
    }

    /// <inheritdoc/>
    public bool ContainsKey(string key) => values.ContainsKey(key);

    /// <inheritdoc/>
    public bool Remove(string key) => values.Remove(key);

    /// <inheritdoc/>
    public bool TryGetValue(string key, out object? value) => values.TryGetValue(key, out value);

    /// <inheritdoc/>
    public void Clear() => values.Clear();

    /// <inheritdoc/>
    public IEnumerator<KeyValuePair<string, object?>> GetEnumerator() => values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    void ICollection<KeyValuePair<string, object?>>.Add(KeyValuePair<string, object?> item) =>
        Add(item.Key, item.Value);

    bool ICollection<KeyValuePair<string, object?>>.Contains(KeyValuePair<string, object?> item) =>
        ((ICollection<KeyValuePair<string, object?>>)values).Contains(item);

    void ICollection<KeyValuePair<string, object?>>.CopyTo(KeyValuePair<string, object?>[] array, int index) =>
        ((ICollection<KeyValuePair<string, object?>>)values).CopyTo(array, index);

    bool ICollection<KeyValuePair<string, object?>>.Remove(KeyValuePair<string, object?> item) =>
        ((ICollection<KeyValuePair<string, object?>>)values).Remove(item);

    private static object? CollectPropertyValue(string key, object? previous, object? value) => key switch
    {
        KnownPropertyKeys.Comment => LongerText(previous, value, MaxCommentLength),
        KnownPropertyKeys.Description => LongerText(previous, value, int.MaxValue),
        KnownPropertyKeys.Tags => MergeTags(previous, value),
        KnownPropertyKeys.Rating => ReadRating(previous) ?? ReadRating(value),
        KnownPropertyKeys.MimeType => value is string mimeType && !string.IsNullOrWhiteSpace(mimeType)
            ? mimeType
            : previous,
        _ => CollectValue(previous, value)
    };

    private static object? CollectValue(object? previous, object? value) => value switch
    {
        null => previous,
        string text when string.IsNullOrWhiteSpace(text) => previous,
        _ when IsNumber(previous) && IsNumber(value) => previous,
        _ => value
    };

    private static bool IsNumber(object? value) =>
        value is byte or sbyte or short or ushort or int or uint or long or ulong or nint or nuint
            or Half or float or double or decimal or Int128 or UInt128;

    private static long? ReadRating(object? value) => value switch
    {
        int stars when stars is >= 1 and <= 5 => stars,
        long stars when stars is >= 1 and <= 5 => stars,
        _ => null
    };

    private static string Clean(string? text) => text?.Replace("\0", string.Empty, StringComparison.Ordinal).Trim() ?? "";

    private static object? LongerText(object? previous, object? value, int maxLength)
    {
        var candidate = Clean(value as string);
        if (candidate.Length > maxLength)
        {
            var length = char.IsHighSurrogate(candidate[maxLength - 1]) ? maxLength - 1 : maxLength;
            candidate = candidate[..length].TrimEnd();
        }

        return candidate.Length > Clean(previous as string).Length ? candidate : previous;
    }

    private static object? MergeTags(object? previous, object? value)
    {
        var incoming = Clean(value as string);
        if (incoming.Length == 0)
        {
            return previous;
        }

        var tags = string.Join("; ", (Clean(previous as string) + ";" + incoming)
            .Split([';', ',', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(tag => tag.Length <= MaxTagLength)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(MaxTagCount));
        return tags.Length > 0 ? tags : previous;
    }
}
