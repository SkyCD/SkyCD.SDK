using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Catalog.Contributions.PropertiesTabs;
using Xunit;

namespace SkyCD.SDK.Tests.Catalog.Contributions;

public sealed class CatalogItemPropertiesTabTests
{
    [Fact]
    public async Task ReadOnlyTabUsesDefaultConfigurationLifecycle()
    {
        var contribution = new TestTab(() => new ReadOnlyTab());
        Assert.Equal(0, ((ICatalogItemPropertiesTab)contribution).Order);
        using var tab = contribution.CreateTab();
        Assert.False(tab.IsChanged);
        Assert.True(await tab.ValidateAsync());
        await tab.CommitAsync();
        await tab.AbortAsync();
    }

    [Fact]
    public void DisposingEditableTabAbortsItsDraft()
    {
        var instance = new EditableTab();
        var contribution = new TestTab(() => instance);
        contribution.CreateTab().Dispose();
        Assert.False(instance.IsChanged);
        Assert.Equal(1, instance.AbortCount);
    }

    private sealed class TestTab(Func<ICatalogItemPropertiesTabInstance> create) : ICatalogItemPropertiesTab
    {
        public string Key => "test";
        public string Title => "Test";
        public ICatalogItemPropertiesTabInstance CreateTab() => create();
    }

    private sealed class ReadOnlyTab : ICatalogItemPropertiesTabInstance
    {
        public object Content { get; } = new();
    }

    private sealed class EditableTab : ICatalogItemPropertiesTabInstance
    {
        public object Content { get; } = new();
        public bool IsChanged { get; private set; } = true;
        public int AbortCount { get; private set; }

        public Task AbortAsync(CancellationToken cancellationToken = default)
        {
            AbortCount++;
            IsChanged = false;
            return Task.CompletedTask;
        }
    }
}
