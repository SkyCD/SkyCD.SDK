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
        Assert.IsAssignableFrom<IProvidesPropertiesTabs>(tabs);
    }

    private sealed class DecorationProvider : IProvidesCatalogItemDecorations
    {
        public IReadOnlyCollection<ICatalogItemDecoration> CatalogItemDecorations => [];
    }

    private sealed class ColumnProvider : IProvidesDetailsColumns
    {
        public IReadOnlyList<IDetailsColumn> DetailsColumns => [];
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
