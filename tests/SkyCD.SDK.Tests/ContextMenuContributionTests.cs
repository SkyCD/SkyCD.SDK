using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Menu;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class ContextMenuContributionTests
{
    [Fact]
    public void DefaultImplementation_ReturnsNoContextMenuContributions()
    {
        IMenuPluginCapability capability = new MenuOnlyPlugin();

        Assert.Empty(capability.GetContextMenuContributions());
    }

    [Fact]
    public void Contribution_DefaultsToDirectItemWithoutAvailabilityFlags()
    {
        var contribution = new ContextMenuContribution("demo.open", "Open");

        Assert.Equal("demo.open", contribution.CommandId);
        Assert.Equal("Open", contribution.Title);
        Assert.Equal(0, contribution.Order);
        Assert.Null(contribution.Submenu);
        Assert.Null(contribution.Description);
        Assert.Null(contribution.CanExecute);
        Assert.False(contribution.RequiresLocalFile);
        Assert.False(contribution.RequiresWritableFormat);
    }

    [Fact]
    public void Contribution_CarriesSubmenuAndAvailabilityMetadata()
    {
        var contribution = new ContextMenuContribution(
            "demo.locate", "Open in Locations", 5, "Locations", RequiresLocalFile: true,
            RequiresWritableFormat: true)
        {
            Description = "Opens the selected entry in Locations",
            CanExecute = _ => true
        };

        Assert.Equal("Locations", contribution.Submenu);
        Assert.Equal(5, contribution.Order);
        Assert.True(contribution.RequiresLocalFile);
        Assert.True(contribution.RequiresWritableFormat);
        Assert.Equal("Opens the selected entry in Locations", contribution.Description);
        Assert.NotNull(contribution.CanExecute);
    }

    private sealed class MenuOnlyPlugin : IMenuPluginCapability
    {
        public IReadOnlyCollection<MenuContribution> GetMenuContributions() => [];

        public System.Threading.Tasks.Task ExecuteMenuCommandAsync(string commandId, MenuCommandContext context,
            System.Threading.CancellationToken cancellationToken = default) =>
            System.Threading.Tasks.Task.CompletedTask;
    }
}
