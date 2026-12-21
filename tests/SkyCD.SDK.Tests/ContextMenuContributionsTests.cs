using SkyCD.SDK.Capabilities.Menu;
using SkyCD.SDK.Collections;
using SkyCD.SDK.Models;
using SkyCD.SDK.Properties;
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
    public async Task DirectItem_HasDefaultStateAndNoChildren()
    {
        IMenuItem contribution = new DirectMenuItem();
        Assert.IsNotAssignableFrom<IAttachesToExistingMenuItem>(contribution);
        using var catalog = new TestCatalog();

        Assert.Empty(contribution.Submenus);
        Assert.Empty(contribution.Icon);
        Assert.Null(contribution.Description);
        Assert.False(contribution.SeparatorBefore);
        Assert.False(contribution.SeparatorAfter);
        Assert.True(await contribution.IsEnabledAsync(catalog));
        Assert.True(await contribution.IsVisibleAsync(catalog));
        await contribution.ExecuteAsync(catalog);
    }

    [Fact]
    public async Task ToggleableContribution_ExposesAvailabilityAndExecutesWithSelection()
    {
        IToggleableMenuItem contribution = new ToggleMenuItem();
        var selectedItem = new CatalogItem("item", "Item", CatalogItemKind.File);
        using var catalog = new TestCatalog();
        IReadOnlyCollection<CatalogItem> selection = new List<CatalogItem> { selectedItem }.AsReadOnly();

        Assert.True(contribution.SeparatorBefore);
        Assert.True(contribution.SeparatorAfter);
        Assert.Equal("Opens the selected entry in Locations", contribution.Description);
        Assert.False(await contribution.IsEnabledAsync(catalog));
        Assert.True(await contribution.IsEnabledAsync(catalog, selection));
        Assert.False(await contribution.IsVisibleAsync(catalog));
        Assert.True(await contribution.IsVisibleAsync(catalog, selection));
        IReadOnlyCollection<CatalogItem> multipleSelection = [selectedItem, new CatalogItem("other", "Other", CatalogItemKind.File)];
        Assert.False(await contribution.IsEnabledAsync(catalog, multipleSelection));
        Assert.True(await contribution.IsVisibleAsync(catalog, multipleSelection));
        Assert.False(contribution.IsActivated);

        await contribution.ExecuteAsync(catalog, selection);

        Assert.True(contribution.IsActivated);
        await contribution.ExecuteAsync(catalog, selection);
        Assert.False(contribution.IsActivated);
    }

    [Fact]
    public async Task MenuItems_ExposeExplicitNestedSubmenus()
    {
        var firstChild = new DirectMenuItem();
        var nestedChild = new ToggleMenuItem();
        IMenuItem secondChild = new SubmenuItem("demo.advanced", "Advanced", [nestedChild]);
        IMenuItem parent = new SubmenuItem("demo.actions", "Actions", [firstChild, secondChild]);
        using var catalog = new TestCatalog();

        Assert.Equal("Actions", parent.Title);
        Assert.Collection(parent.Submenus,
            item => Assert.Same(firstChild, item),
            item => Assert.Same(secondChild, item));
        Assert.Equal("Advanced", secondChild.Title);
        Assert.Same(nestedChild, Assert.Single(secondChild.Submenus));
        Assert.True(await parent.IsEnabledAsync(catalog));
        Assert.True(await parent.IsVisibleAsync(catalog));
        await parent.ExecuteAsync(catalog);
    }

    [Fact]
    public void AttachedMenu_IdentifiesExistingHostMenu()
    {
        IMenuPluginCapability capability = new MenuOnlyPlugin();
        IAttachesToExistingMenuItem attachment = Assert.Single(capability.MenuContributions);

        Assert.Equal("Tools", attachment.Location);
        Assert.Equal(5, attachment.Order);
        Assert.Equal("Plugin actions", attachment.Title);
        Assert.NotEmpty(attachment.Icon);
        Assert.IsNotAssignableFrom<IAttachesToExistingMenuItem>(Assert.Single(attachment.Submenus));
    }

    [Fact]
    public void ContextMenu_AttachesToRootMenu()
    {
        IMenuPluginCapability capability = new ContextMenuPlugin();
        IAttachesToExistingMenuItem attachment = Assert.Single(capability.ContextMenuContributions);

        Assert.Equal("", attachment.Location);
        Assert.Equal(0, attachment.Order);
    }

    [Theory]
    [InlineData(false, "Tools")]
    [InlineData(true, "")]
    public async Task ToggleableMenuItem_CanBeRegisteredAsAnAttachment(bool contextMenu, string location)
    {
        IMenuPluginCapability capability = new ToggleMenuPlugin();
        IAttachesToExistingMenuItem attachment = Assert.Single(contextMenu
            ? capability.ContextMenuContributions
            : capability.MenuContributions);
        var toggle = Assert.IsAssignableFrom<IToggleableMenuItem>(attachment);
        using var catalog = new TestCatalog();
        IReadOnlyCollection<CatalogItem> selection = [new CatalogItem("item", "Item", CatalogItemKind.File)];

        Assert.Equal(location, attachment.Location);
        Assert.False(toggle.IsActivated);
        await attachment.ExecuteAsync(catalog, selection);
        Assert.True(toggle.IsActivated);
    }

    private sealed class ToggleMenuPlugin : IMenuPluginCapability
    {
        public IReadOnlyCollection<IAttachesToExistingMenuItem> MenuContributions => [new AttachedToggleMenuItem("Tools")];
        public IReadOnlyCollection<IAttachesToExistingMenuItem> ContextMenuContributions => [new AttachedToggleMenuItem("")];
    }

    private sealed class AttachedToggleMenuItem(string location) : ToggleMenuItem, IAttachesToExistingMenuItem
    {
        public string Location => location;
    }

    private sealed class ContextMenuPlugin : IMenuPluginCapability
    {
        public IReadOnlyCollection<IAttachesToExistingMenuItem> MenuContributions => [];
        public IReadOnlyCollection<IAttachesToExistingMenuItem> ContextMenuContributions => [new RootMenuItem()];
    }

    private sealed class RootMenuItem : IAttachesToExistingMenuItem
    {
        public string CommandId => "demo.root";
        public string Title => "Actions";
        public string Location => "";
    }

    private sealed class AttachedMenuItem : IAttachesToExistingMenuItem
    {
        public string CommandId => "demo.attached";
        public string Title => "Plugin actions";
        public byte[] Icon { get; } = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 16 16\"><circle cx=\"8\" cy=\"8\" r=\"6\"/></svg>"u8.ToArray();
        public string Location => "Tools";
        public int Order => 5;
        public IReadOnlyCollection<IMenuItem> Submenus => [new DirectMenuItem()];
    }

    private sealed class SubmenuItem(string commandId, string title, IReadOnlyCollection<IMenuItem> submenus) : IMenuItem
    {
        public string CommandId => commandId;
        public string Title => title;
        public IReadOnlyCollection<IMenuItem> Submenus => submenus;
    }

    private sealed class TestCatalog : ICatalog
    {
        public string Id => "catalog";
        public PropertiesCollection Properties { get; } = new();
        public ICatalogItemsCollection Items => throw new NotSupportedException();
        public Task SaveAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void Dispose()
        {
        }
    }

    private sealed class MenuOnlyPlugin : IMenuPluginCapability
    {
        public IReadOnlyCollection<IAttachesToExistingMenuItem> MenuContributions => [new AttachedMenuItem()];
    }

    private sealed class DirectMenuItem : IMenuItem
    {
        public string CommandId => "demo.open";
        public string Title => "Open";
        public Task ExecuteAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems,
            CancellationToken cancellationToken = default)
        {
            Assert.Empty(selectedCatalogItems);
            return Task.CompletedTask;
        }
    }

    private class ToggleMenuItem : IToggleableMenuItem
    {
        public string CommandId => "demo.locate";
        public string Title => "Open in Locations";
        public bool SeparatorBefore => true;
        public bool SeparatorAfter => true;
        public string Description => "Opens the selected entry in Locations";
        public bool IsActivated { get; private set; }

        public Task<bool> IsEnabledAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
            Task.FromResult(activeCatalog.Id == "catalog" && selectedCatalogItems.Count == 1);

        public Task<bool> IsVisibleAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
            Task.FromResult(activeCatalog.Id == "catalog" && selectedCatalogItems.Count > 0);

        public Task ExecuteAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            IsActivated = activeCatalog.Id == "catalog" && selectedCatalogItems.Count == 1 && !IsActivated;
            return Task.CompletedTask;
        }
    }
}
