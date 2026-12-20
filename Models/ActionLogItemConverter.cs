using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SkyCD.SDK.Models;

internal sealed class ActionLogItemConverter : JsonConverter<IActionLogItem>
{
    public override IActionLogItem? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        JsonSerializer.Deserialize<ActionLogItem>(ref reader, options);

    public override void Write(Utf8JsonWriter writer, IActionLogItem value, JsonSerializerOptions options) =>
        JsonSerializer.Serialize(writer, value as ActionLogItem ?? new ActionLogItem(
            value.Id, value.ModelType, value.ItemId, value.Date, value.PluginId, value.Operation,
            value.CollectionName), options);
}
