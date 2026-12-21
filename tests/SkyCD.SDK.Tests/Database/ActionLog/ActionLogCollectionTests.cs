using System;
using System.Linq;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Database.ActionLog;
using Xunit;

namespace SkyCD.SDK.Tests.Database.ActionLog;

public sealed class ActionLogCollectionTests
{
    [Fact]
    public void ActionLogItemsCanBeQueried()
    {
        var action = new TestActionLogItem
        {
            Id = Guid.NewGuid(),
            ModelType = typeof(CatalogItem),
            ItemId = "entry",
            Date = DateTimeOffset.UtcNow,
            PluginId = "plugin-id",
            Operation = ActionLogOperation.Created,
            CollectionName = "items"
        };
        var history = new TestActionLogCollection();
        history.Append(action);
        IActionLogCollection actionLog = history;

        Assert.Equal(action, actionLog.FindById(action.Id));
        Assert.Single(actionLog.Where(entry => entry.PluginId == "plugin-id"));
        Assert.True(actionLog.IsReadOnly);
        Assert.Throws<NotSupportedException>(() => actionLog.Add(action));
    }
}
