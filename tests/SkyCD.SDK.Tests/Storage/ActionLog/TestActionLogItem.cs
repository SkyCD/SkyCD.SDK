using System;
using SkyCD.SDK.Storage.ActionLog;

namespace SkyCD.SDK.Tests.Storage.ActionLog;

internal sealed class TestActionLogItem : IActionLogItem
{
    public Guid Id { get; init; }
    public required Type ModelType { get; init; }
    public required string ItemId { get; init; }
    public DateTimeOffset Date { get; init; }
    public string? PluginId { get; init; }
    public ActionLogOperation Operation { get; init; }
    public required string CollectionName { get; init; }
}
