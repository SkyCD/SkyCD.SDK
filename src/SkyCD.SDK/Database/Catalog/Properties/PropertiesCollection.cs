using System;
using System.Collections;
using System.Collections.Generic;

namespace SkyCD.SDK.Database.Catalog.Properties;

/// <summary>A mutable property bag for ordinary edits.</summary>
public sealed class PropertiesCollection : IPropertiesCollection, IReadOnlyDictionary<string, object?>
{
    private readonly Dictionary<string, object?> values;

    /// <summary>Creates a collection with ordinal property keys.</summary>
    public PropertiesCollection() : this(StringComparer.Ordinal)
    {
    }

    /// <summary>Creates a collection using the supplied property key comparer.</summary>
    public PropertiesCollection(IEqualityComparer<string> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        values = new Dictionary<string, object?>(comparer);
    }

    /// <summary>Copies an existing property bag, preserving its key comparer when available.</summary>
    public PropertiesCollection(IEnumerable<KeyValuePair<string, object?>> properties) : this(properties, properties switch
    {
        PropertiesCollection collection => collection.values.Comparer,
        Dictionary<string, object?> dictionary => dictionary.Comparer,
        _ => StringComparer.Ordinal
    })
    {
    }

    /// <summary>Copies an existing property bag using the supplied property key comparer.</summary>
    public PropertiesCollection(IEnumerable<KeyValuePair<string, object?>> properties, IEqualityComparer<string> comparer)
    {
        ArgumentNullException.ThrowIfNull(properties);
        ArgumentNullException.ThrowIfNull(comparer);
        values = new Dictionary<string, object?>(properties, comparer);
    }

    /// <inheritdoc cref="IDictionary{TKey,TValue}.this"/>
    public object? this[string key]
    {
        get => values[key];
        set => values[key] = value;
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

    /// <inheritdoc/>
    public T? GetValue<T>(string key) => values.TryGetValue(key, out var value) && value is T typed ? typed : default;

    /// <inheritdoc/>
    public void Add(string key, object? value) => values.Add(key, value);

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
}
