using System;
using System.Text.Json.Serialization;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.ActionLog;

/// <summary>A committed action on a model in a collection.</summary>
public interface IActionLogItem : IModel<Guid>
{
    /// <summary>The type of model affected by the action.</summary>
    [JsonPropertyName("model_type")]
    Type ModelType { get; }

    /// <summary>The identifier of the affected model.</summary>
    [JsonPropertyName("item_id")]
    string ItemId { get; }

    /// <summary>The time and UTC offset when the action was recorded.</summary>
    [JsonPropertyName("date")]
    DateTimeOffset Date { get; }

    /// <summary>The plugin that performed the action, or null for a host action.</summary>
    [JsonPropertyName("plugin_id")]
    string? PluginId { get; }

    /// <summary>The operation performed on the model.</summary>
    [JsonPropertyName("operation")]
    ActionLogOperation Operation { get; }

    /// <summary>The name of the collection that owns the affected model.</summary>
    [JsonPropertyName("collection_name")]
    string CollectionName { get; }
}
