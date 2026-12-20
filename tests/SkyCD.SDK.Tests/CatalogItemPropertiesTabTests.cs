using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogItemPropertiesTabTests
{
    [Fact]
    public async Task ReadOnlyTabUsesDefaultConfigurationLifecycle()
    {
        var contribution = new EntryDetailsTabContribution("read-only", "Read only", 0, () => new ReadOnlyTab());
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
        var contribution = new EntryDetailsTabContribution("editable", "Editable", 0, () => instance);
        contribution.CreateTab().Dispose();
        Assert.False(instance.IsChanged);
        Assert.Equal(1, instance.AbortCount);
    }

    private sealed class ReadOnlyTab : ICatalogItemPropertiesTab
    {
        public object Content { get; } = new();
    }

    private sealed class EditableTab : ICatalogItemPropertiesTab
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
