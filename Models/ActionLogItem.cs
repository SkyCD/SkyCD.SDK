using System;
using System.Text.Json.Serialization;

namespace SkyCD.SDK.Models;

/// <summary>A committed action with a unique log entry ID and the affected model ID.</summary>
[method: JsonConstructor]
public sealed record ActionLogItem(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("model_type")] string ModelTypeName,
    [property: JsonPropertyName("item_id")] string ItemId,
    [property: JsonPropertyName("date")] DateTime Date,
    [property: JsonPropertyName("plugin_id")] string? PluginId,
    [property: JsonPropertyName("operation")] ActionLogOperation Operation,
    [property: JsonPropertyName("collection_name")] string CollectionName) : IActionLogItem
{
    /// <summary>The type of model affected by the action.</summary>
    [JsonIgnore]
    public Type ModelType => Type.GetType(ModelTypeName, throwOnError: true)!;

    /// <summary>Creates an action for the supplied model type.</summary>
    public ActionLogItem(Guid id, Type modelType, string itemId, DateTime date, string? pluginId,
        ActionLogOperation operation, string collectionName)
        : this(id, modelType.AssemblyQualifiedName ?? throw new ArgumentException("The model type must have an assembly identity.", nameof(modelType)),
            itemId, date, pluginId, operation, collectionName)
    {
    }
}
