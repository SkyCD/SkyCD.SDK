using System.Collections.Generic;

namespace SkyCD.SDK.Properties;

/// <summary>Provides typed access to read-only catalog property bags.</summary>
public static class PropertyDictionaryExtensions
{
    /// <summary>Gets the property as the requested type, or the default value when it is missing or of another type.</summary>
    public static T? GetValue<T>(this IReadOnlyDictionary<string, object?> properties, string key) =>
        properties.TryGetValue(key, out var value) && value is T typed ? typed : default;
}
