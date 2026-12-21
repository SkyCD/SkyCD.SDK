using System.Collections.Generic;

namespace SkyCD.SDK.Database.Catalog.Properties;

/// <summary>A mutable collection of catalog properties.</summary>
public interface IPropertiesCollection : IDictionary<string, object?>
{
    /// <summary>Gets the property as the requested type, or the default value when it is missing or of another type.</summary>
    T? GetValue<T>(string key) => TryGetValue(key, out var value) && value is T typed ? typed : default;
}
