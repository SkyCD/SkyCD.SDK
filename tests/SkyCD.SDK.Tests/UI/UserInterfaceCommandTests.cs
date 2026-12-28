using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.UI;
using SkyCD.SDK.UI.Menu;
using SkyCD.SDK.UI.Toolbars;
using Xunit;

namespace SkyCD.SDK.Tests.UI;

public sealed class UserInterfaceCommandTests
{
    [Fact]
    public async Task MenuAndToolbarShareCallbacksAndCanUseSeparateArtwork()
    {
        IUserInterfaceCommand command = new TestCommand();
        IPositionedMenuItem menu = command;
        IToolbarButton toolbar = command;

        Assert.Equal(menu.CommandId, toolbar.CommandId);
        Assert.Equal(menu.Title, toolbar.Title);
        Assert.Equal(menu.Description, toolbar.Description);
        Assert.False(await command.IsVisibleAsync(null!));
        Assert.False(await menu.IsVisibleAsync(null!));
        Assert.False(await toolbar.IsVisibleAsync(null!));
        Assert.Empty(menu.Icon);
        Assert.Same(command.ToolbarIcon, toolbar.Icon);
        Assert.True(await menu.IsEnabledAsync(null!));
        Assert.True(await toolbar.IsEnabledAsync(null!));

        await menu.ExecuteAsync(null!);
        await toolbar.ExecuteAsync(null!);
        Assert.Equal(2, ((TestCommand)command).Executions);
    }

    private sealed class TestCommand : IUserInterfaceCommand
    {
        public int Executions { get; private set; }
        public string Location => "File";
        public byte[] ToolbarIcon { get; } = [1];

        string IMenuItem.CommandId => "sample";
        string IMenuItem.Description => "Sample command";
        string IMenuItem.Title => "Sample";

        public Task ExecuteAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems,
            CancellationToken cancellationToken)
        {
            Executions++;
            return Task.CompletedTask;
        }

        public Task<bool> IsEnabledAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
            Task.FromResult(selectedCatalogItems.Count == 0);

        Task<bool> IUserInterfaceCommand.IsVisibleAsync(ICatalog activeCatalog, IReadOnlyCollection<CatalogItem> selectedCatalogItems) =>
            Task.FromResult(false);
    }
}
