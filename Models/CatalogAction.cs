using System;
using System.Text.Json.Serialization;

namespace SkyCD.SDK.Models;

/// <summary>A committed catalog mutation recorded by the host.</summary>
public sealed record CatalogAction(string Id,
    [property: JsonPropertyName("catalog_collection")] string CollectionName,
    [property: JsonPropertyName("item_id")] string ItemId,
    DateTimeOffset Timestamp,
    [property: JsonPropertyName("actor_kind")] string ActorKind,
    [property: JsonPropertyName("actor_id")] string ActorId,
    string Operation,
    [property: JsonPropertyName("before")] string? BeforeJson,
    [property: JsonPropertyName("after")] string? AfterJson) : IModel<string>;
