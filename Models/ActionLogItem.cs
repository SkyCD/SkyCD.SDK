using System;
using System.Text.Json.Serialization;

namespace SkyCD.SDK.Models;

/// <summary>A committed action with a unique log entry ID and the affected model ID.</summary>
public sealed record ActionLogItem(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("model_type"), JsonConverter(typeof(ActionLogModelTypeConverter))] Type ModelType,
    [property: JsonPropertyName("item_id")] string ItemId,
    [property: JsonPropertyName("date")] DateTime Date,
    [property: JsonPropertyName("plugin_id")] string? PluginId,
    [property: JsonPropertyName("operation")] ActionLogOperation Operation,
    [property: JsonPropertyName("collection_name")] string CollectionName) : IActionLogItem;
