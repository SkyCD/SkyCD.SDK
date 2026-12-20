using System;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Toolbars;
using SkyCD.SDK.Models;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogContributionCapabilityTests
{
    [Fact]
    public void ContributionsCanBeImplementedIndependently()
    {
        IPluginCapability decorations = new DecorationProvider();
        IPluginCapability columns = new ColumnProvider();
        IPluginCapability toolbars = new ToolbarProvider();
        IPluginCapability tabs = new TabsProvider();

        Assert.IsAssignableFrom<IProvidesCatalogItemDecorations>(decorations);
        Assert.IsNotAssignableFrom<IProvidesDetailsColumns>(decorations);
        Assert.IsAssignableFrom<IProvidesDetailsColumns>(columns);
        Assert.IsNotAssignableFrom<IProvidesCatalogItemDecorations>(columns);
        Assert.IsAssignableFrom<IProvidesToolbar>(toolbars);
        Assert.IsNotAssignableFrom<INotifyCatalogDataChanged>(toolbars);
        Assert.IsAssignableFrom<IProvidesPropertiesTabs>(tabs);
        Assert.IsNotAssignableFrom<INotifyCatalogDataChanged>(tabs);
    }

    [Fact]
    public void DecorationsAndColumnsShareTheDataChangeNotification()
    {
        var provider = new CombinedProvider();
        INotifyCatalogDataChanged decorations = (IProvidesCatalogItemDecorations)provider;
        INotifyCatalogDataChanged columns = (IProvidesDetailsColumns)provider;
        var notifications = 0;

        Assert.Same(decorations, columns);
        decorations.DataChanged += (_, _) => notifications++;

        provider.NotifyDataChanged();

        Assert.Equal(1, notifications);
    }

    private sealed class DecorationProvider : IProvidesCatalogItemDecorations
    {
        public event EventHandler? DataChanged
        {
            add { }
            remove { }
        }

        public IReadOnlyCollection<ICatalogItemDecoration> CatalogItemDecorations => [];
    }

    private sealed class ColumnProvider : IProvidesDetailsColumns
    {
        public event EventHandler? DataChanged
        {
            add { }
            remove { }
        }

        public IReadOnlyList<IDetailsColumn> DetailsColumns => [];
    }

    private sealed class CombinedProvider : IProvidesCatalogItemDecorations, IProvidesDetailsColumns
    {
        public event EventHandler? DataChanged;
        public IReadOnlyCollection<ICatalogItemDecoration> CatalogItemDecorations => [];
        public IReadOnlyList<IDetailsColumn> DetailsColumns => [];

        public void NotifyDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
    }

    private sealed class ToolbarProvider : IProvidesToolbar
    {
        public IReadOnlyList<ToolbarContribution> Toolbars => [];
    }

    private sealed class TabsProvider : IProvidesPropertiesTabs
    {
        public IReadOnlyList<ICatalogItemPropertiesTab> GetEntryDetailsTabs(CatalogItem entry) => [];
    }
}
