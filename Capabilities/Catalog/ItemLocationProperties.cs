using System;
using System.Collections.Generic;
using System.Text.Json;
using SkyCD.SDK.Capabilities.Properties;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Reads typed item locations from catalog property bags.</summary>
public static class ItemLocationProperties
{
    private static readonly JsonSerializerOptions LocationJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>Reads the canonical location from an in-memory or JSON-deserialized property bag.</summary>
    /// <returns>The location, or null when the property is missing or malformed.</returns>
    public static ItemLocation? GetItemLocation(this IReadOnlyDictionary<string, object?> properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        return properties.TryGetValue(KnownPropertyKeys.ItemLocation, out var value) ? ReadLocation(value) : null;
    }

    /// <inheritdoc cref="GetItemLocation(IReadOnlyDictionary{string, object})"/>
    public static ItemLocation? GetItemLocation(this IPropertiesCollection properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        return properties.TryGetValue(KnownPropertyKeys.ItemLocation, out var value) ? ReadLocation(value) : null;
    }

    private static ItemLocation? ReadLocation(object? value)
    {
        if (value is ItemLocation location)
        {
            return location;
        }

        try
        {
            return value switch
            {
                JsonElement { ValueKind: JsonValueKind.Object } json =>
                    json.Deserialize<ItemLocation>(LocationJsonOptions),
                IPropertiesCollection fields =>
                    JsonSerializer.SerializeToElement(fields).Deserialize<ItemLocation>(LocationJsonOptions),
                IReadOnlyDictionary<string, object?> fields =>
                    JsonSerializer.SerializeToElement(fields).Deserialize<ItemLocation>(LocationJsonOptions),
                _ => null
            };
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
