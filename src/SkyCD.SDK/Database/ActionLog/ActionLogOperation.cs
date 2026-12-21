using System.Text.Json.Serialization;

namespace SkyCD.SDK.Database.ActionLog;

/// <summary>The operation performed on a model.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ActionLogOperation>))]
public enum ActionLogOperation
{
    /// <summary>A new model was created.</summary>
    Created,
    /// <summary>An existing model was replaced.</summary>
    Replaced,
    /// <summary>An existing model was deleted.</summary>
    Deleted,
    /// <summary>An existing model was updated.</summary>
    Updated
}
