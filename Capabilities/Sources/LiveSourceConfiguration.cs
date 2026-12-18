using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Reads the nested configuration of a live source folder.</summary>
public static class LiveSourceConfiguration
{
    private static readonly JsonSerializerOptions ModelOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>The required configuration field controlling whether the source is enabled.</summary>
    public static readonly string IsEnabledProperty = JsonNamingPolicy.CamelCase.ConvertName(nameof(ILiveSourceConfigurationModel.IsEnabled));

    /// <summary>Returns whether the configuration enables its live source.</summary>
    public static bool IsEnabled(IReadOnlyDictionary<string, object?> configuration) =>
        configuration.GetValueOrDefault(IsEnabledProperty) switch
        {
            false => false,
            string value when bool.TryParse(value, out var enabled) => enabled,
            JsonElement { ValueKind: JsonValueKind.False } => false,
            _ => true
        };

    /// <summary>Returns the configured fields from the catalog property object.</summary>
    public static IReadOnlyDictionary<string, object?> Read(object? configurationValue)
    {
        return configurationValue switch
        {
            IReadOnlyDictionary<string, object?> configuration => configuration,
            ILiveSourceConfigurationModel model => ReadJson(JsonSerializer.SerializeToElement(model, model.GetType(), ModelOptions)),
            JsonElement { ValueKind: JsonValueKind.Object } json => ReadJson(json),
            _ => ReadOnlyDictionary<string, object?>.Empty
        };
    }

    /// <summary>Deserializes the folder's configuration into the model declared by its live source.</summary>
    public static ILiveSourceConfigurationModel Parse(object? configurationValue, Type modelType)
    {
        ArgumentNullException.ThrowIfNull(modelType);
        if (!typeof(ILiveSourceConfigurationModel).IsAssignableFrom(modelType) || modelType.IsAbstract)
        {
            throw new ArgumentException("Expected a concrete live source configuration model.", nameof(modelType));
        }

        if (configurationValue is ILiveSourceConfigurationModel model &&
            modelType.IsInstanceOfType(model))
        {
            return model;
        }

        var configuration = new Dictionary<string, object?>(Read(configurationValue), StringComparer.Ordinal);
        configuration[IsEnabledProperty] = IsEnabled(configuration);
        return (ILiveSourceConfigurationModel)JsonSerializer.Deserialize(
            JsonSerializer.SerializeToElement(configuration, ModelOptions), modelType, ModelOptions)!;
    }

    private static IReadOnlyDictionary<string, object?> ReadJson(JsonElement json)
    {
        var configuration = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var field in json.EnumerateObject())
        {
            configuration[field.Name] = field.Value.ValueKind switch
            {
                JsonValueKind.String => field.Value.GetString(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null => null,
                _ => field.Value.Clone()
            };
        }

        return configuration;
    }
}
