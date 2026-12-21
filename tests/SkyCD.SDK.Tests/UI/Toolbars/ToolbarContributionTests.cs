using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Database.Catalog.Properties;
using SkyCD.SDK.UI.Menu;
using SkyCD.SDK.UI.Toolbars;
using Xunit;

namespace SkyCD.SDK.Tests.UI.Toolbars;

public sealed class ToolbarContributionTests
{
    [Fact]
    public async Task ToolbarButtonsExecuteIndependentlyOfMenuContributions()
    {
        IToolbarCapability provider = new ToolbarProvider();
        Assert.IsNotAssignableFrom<IMenuPluginCapability>(provider);
        var toolbar = Assert.Single(provider.Toolbars);
        Assert.Equal("demo.toolbar", toolbar.Id);
        Assert.Equal("Demo toolbar", toolbar.Title);
        Assert.Equal(0, toolbar.Order);

        var button = Assert.IsType<SelectionButton>(toolbar.Buttons[0]);
        IToolbarButton contribution = button;
        Assert.Equal("demo.selection", contribution.CommandId);
        Assert.Equal("Selection", contribution.Title);
        Assert.NotEmpty(contribution.Icon);
        Assert.Equal("Run on the selected item", contribution.Description);

        using var catalog = new TestCatalog();
        IReadOnlyCollection<CatalogItem> selection = [new CatalogItem("item", "Item", CatalogItemKind.File)];
        Assert.False(await contribution.IsEnabledAsync(catalog));
        Assert.True(await contribution.IsEnabledAsync(catalog, selection));

        await contribution.ExecuteAsync(catalog, selection);
        Assert.Same(catalog, button.Catalog);
        Assert.Same(selection, button.Selection);

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            contribution.ExecuteAsync(catalog, selection, cancellation.Token));
    }

    [Fact]
    public async Task ButtonDefaultsSupportCommandsWithoutSelection()
    {
        var button = new StandaloneButton();
        IToolbarButton contribution = button;
        using var catalog = new TestCatalog();

        Assert.Empty(contribution.Icon);
        Assert.Null(contribution.Description);
        Assert.True(await contribution.IsEnabledAsync(catalog));
        await contribution.ExecuteAsync(catalog);
        Assert.True(button.Executed);
    }

    private sealed class ToolbarProvider : IToolbarCapability
    {
        public IReadOnlyList<IToolbar> Toolbars => [new DemoToolbar()];
    }

    private sealed class DemoToolbar : IToolbar
    {
        public string Id => "demo.toolbar";
        public string Title => "Demo toolbar";
        public IReadOnlyList<IToolbarButton> Buttons => [new SelectionButton(), new StandaloneButton()];
    }

    private sealed class SelectionButton : IToolbarButton
    {
        public string CommandId => "demo.selection";
        public string Title => "Selection";
        public byte[] Icon => "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 16 16\"><circle cx=\"8\" cy=\"8\" r=\"6\"/></svg>"u8.ToArray();
        public string Description => "Run on the selected item";
        public ICatalog? Catalog { get; private set; }
        public IReadOnlyCollection<CatalogItem>? Selection { get; private set; }

        public Task<bool> IsEnabledAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
            Task.FromResult(activeCatalog.Id == "catalog" && selectedCatalogItems.Count == 1);

        public Task ExecuteAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Catalog = activeCatalog;
            Selection = selectedCatalogItems;
            return Task.CompletedTask;
        }
    }

    private sealed class StandaloneButton : IToolbarButton
    {
        public string CommandId => "demo.standalone";
        public string Title => "Standalone";
        public bool Executed { get; private set; }

        public Task ExecuteAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems,
            CancellationToken cancellationToken = default)
        {
            Assert.Empty(selectedCatalogItems);
            Executed = true;
            return Task.CompletedTask;
        }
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
}
