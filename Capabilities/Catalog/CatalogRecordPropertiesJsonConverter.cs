using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using SkyCD.SDK.Capabilities.Properties;

namespace SkyCD.SDK.Capabilities.Catalog;

internal sealed class CatalogRecordPropertiesJsonConverter : JsonConverter<IReadOnlyDictionary<string, object?>>
{
    public override IReadOnlyDictionary<string, object?>? Read(ref Utf8JsonReader reader, Type typeToConvert,
        JsonSerializerOptions options)
    {
        var properties = JsonSerializer.Deserialize<Dictionary<string, object?>>(ref reader, options);
        if (properties?.TryGetValue(KnownPropertyKeys.ItemLocation, out var value) == true &&
            value is JsonElement { ValueKind: JsonValueKind.Object } location)
        {
            try
            {
                properties[KnownPropertyKeys.ItemLocation] = location.Deserialize<ItemLocation>(options);
            }
            catch (JsonException)
            {
                // Preserve malformed property data so a catalog can still be opened.
            }
        }

        return properties;
    }

    public override void Write(Utf8JsonWriter writer, IReadOnlyDictionary<string, object?> value,
        JsonSerializerOptions options) => JsonSerializer.Serialize(writer, value, options);
}
