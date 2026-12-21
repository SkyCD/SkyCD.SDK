using System.Collections.Generic;
using SkyCD.SDK.UI.StatusBar;
using Xunit;

namespace SkyCD.SDK.Tests.UI.StatusBar;

public sealed class StatusBarIconTests
{
    [Fact]
    public void ChangesNotifyOnlyOnceAndActionsRaiseSeparateEvents()
    {
        var icon = new StatusBarIcon();
        var changes = new List<string?>();
        var clicks = 0;
        var doubleClicks = 0;
        icon.PropertyChanged += (_, args) => changes.Add(args.PropertyName);
        icon.Click += (_, _) => clicks++;
        icon.DoubleClick += (_, _) => doubleClicks++;

        icon.IsVisible = false;
        icon.IsVisible = false;
        icon.Tooltip = "Stopped";
        icon.Icon = [1];
        icon.OnClick();
        icon.OnDoubleClick();

        Assert.Equal([nameof(StatusBarIcon.IsVisible), nameof(StatusBarIcon.Tooltip), nameof(StatusBarIcon.Icon)], changes);
        Assert.Equal(1, clicks);
        Assert.Equal(1, doubleClicks);
    }
}
