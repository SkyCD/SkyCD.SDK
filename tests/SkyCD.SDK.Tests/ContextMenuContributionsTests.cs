using SkyCD.SDK.Capabilities.Menu;
using SkyCD.SDK.Models;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class ContextMenuContributionsTests
{
    [Fact]
    public void DefaultImplementation_ReturnsNoContextMenuContributions()
    {
        IMenuPluginCapability capability = new MenuOnlyPlugin();

        Assert.Empty(capability.ContextMenuContributions);
    }

    [Fact]
    public void DirectItem_NeedsNoLocation()
    {
        IMenuContribution contribution = Assert.Single(new MenuOnlyPlugin().MenuContributions);

        Assert.Equal("", contribution.Location);
        Assert.Equal(0, contribution.Order);
        Assert.Null(contribution.Description);
        Assert.True(contribution.CanExecute(new MenuCommandAvailabilityContext([], false)));
        Assert.False(contribution.RequiresLocalFile);
        Assert.False(contribution.RequiresWritableFormat);
    }

    [Fact]
    public async Task ToggleableContribution_ExposesAvailabilityAndExecutesWithSelection()
    {
        IMenuToggleableContribution contribution = new ToggleMenuItem();
        var selectedItem = new CatalogItem("item", "Item", CatalogItemKind.File);
        var context = new MenuCommandContext { Selection = [selectedItem] };

        Assert.Equal("Locations", contribution.Location);
        Assert.Equal(5, contribution.Order);
        Assert.True(contribution.RequiresLocalFile);
        Assert.True(contribution.RequiresWritableFormat);
        Assert.Equal("Opens the selected entry in Locations", contribution.Description);
        Assert.False(contribution.CanExecute(new MenuCommandAvailabilityContext([], false)));
        Assert.True(contribution.CanExecute(new MenuCommandAvailabilityContext(context.Selection, true)));
        Assert.False(contribution.IsActivated);

        await contribution.Execute(context);

        Assert.True(contribution.IsActivated);
        await contribution.Execute(context);
        Assert.False(contribution.IsActivated);
    }

    private sealed class MenuOnlyPlugin : IMenuPluginCapability
    {
        public IReadOnlyCollection<IMenuContribution> MenuContributions => [new DirectMenuItem()];
    }

    private sealed class DirectMenuItem : IMenuContribution
    {
        public string CommandId => "demo.open";
        public string Title => "Open";
        public Task Execute(MenuCommandContext context, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed class ToggleMenuItem : IMenuToggleableContribution
    {
        public string CommandId => "demo.locate";
        public string Title => "Open in Locations";
        public string Location => "Locations";
        public int Order => 5;
        public bool RequiresLocalFile => true;
        public bool RequiresWritableFormat => true;
        public string Description => "Opens the selected entry in Locations";
        public bool IsActivated { get; private set; }

        public bool CanExecute(MenuCommandAvailabilityContext context) => context.Selection.Count == 1;

        public Task Execute(MenuCommandContext context, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            IsActivated = context.Selection.Count == 1 && !IsActivated;
            return Task.CompletedTask;
        }
    }
}
