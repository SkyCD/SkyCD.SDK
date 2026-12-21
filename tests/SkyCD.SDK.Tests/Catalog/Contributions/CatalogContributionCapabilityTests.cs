using System.Collections.Generic;
using SkyCD.SDK.Catalog.Contributions.Columns;
using SkyCD.SDK.Catalog.Contributions.Decorations;
using SkyCD.SDK.Catalog.Contributions.PropertiesTabs;
using SkyCD.SDK.Catalog.Items;
using SkyCD.SDK.Plugins;
using SkyCD.SDK.UI.Toolbars;
using Xunit;

namespace SkyCD.SDK.Tests.Catalog.Contributions;

public sealed class CatalogContributionCapabilityTests
{
    [Fact]
    public void ContributionsCanBeImplementedIndependently()
    {
        IPluginCapability decorations = new DecorationProvider();
        IPluginCapability columns = new ColumnProvider();
        IPluginCapability toolbars = new ToolbarProvider();
        IPluginCapability tabs = new TabsProvider();

        Assert.IsAssignableFrom<ICatalogItemDecorationsCapability>(decorations);
        Assert.IsNotAssignableFrom<IDetailsColumnsCapability>(decorations);
        Assert.IsAssignableFrom<IDetailsColumnsCapability>(columns);
        Assert.IsNotAssignableFrom<ICatalogItemDecorationsCapability>(columns);
        Assert.IsAssignableFrom<IToolbarCapability>(toolbars);
        Assert.IsAssignableFrom<IPropertiesTabsCapability>(tabs);
    }

    private sealed class DecorationProvider : ICatalogItemDecorationsCapability
    {
        public IReadOnlyCollection<ICatalogItemDecoration> CatalogItemDecorations => [];
    }

    private sealed class ColumnProvider : IDetailsColumnsCapability
    {
        public IReadOnlyList<IDetailsColumn> DetailsColumns => [];
    }

    private sealed class ToolbarProvider : IToolbarCapability
    {
        public IReadOnlyList<IToolbar> Toolbars => [];
    }

    private sealed class TabsProvider : IPropertiesTabsCapability
    {
        public IReadOnlyList<ICatalogItemPropertiesTab> GetEntryDetailsTabs(CatalogItem entry) => [];
    }
}
