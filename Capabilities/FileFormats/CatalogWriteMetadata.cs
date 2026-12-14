using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>Catalog-wide metadata for a write that can apply its assessed data loss.</summary>
public sealed class CatalogWriteMetadata(IReadOnlyDictionary<string, object?>? sections)
    : IReadOnlyDictionary<string, object?>
{
    private readonly IReadOnlyDictionary<string, object?> metadata =
        sections ?? ReadOnlyDictionary<string, object?>.Empty;

    /// <inheritdoc />
    public int Count => metadata.Count;

    /// <inheritdoc />
    public IEnumerable<string> Keys => metadata.Keys;

    /// <inheritdoc />
    public IEnumerable<object?> Values => metadata.Values;

    /// <inheritdoc />
    public object? this[string key] => metadata[key];

    /// <inheritdoc />
    public bool ContainsKey(string key) => metadata.ContainsKey(key);

    /// <inheritdoc />
    public bool TryGetValue(string key, out object? value) => metadata.TryGetValue(key, out value);

    /// <inheritdoc />
    public IEnumerator<KeyValuePair<string, object?>> GetEnumerator() => metadata.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
