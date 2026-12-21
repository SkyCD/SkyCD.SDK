using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using Xunit;

namespace SkyCD.SDK.Tests.Database.Catalog;

public sealed class CatalogObjectTests
{
    [Fact]
    public async Task CatalogItemRejectsSaveWhenNotBoundToACatalog()
    {
        var item = new CatalogItem("entry", "Entry", CatalogItemKind.File);

        await Assert.ThrowsAsync<NotSupportedException>(() => item.SaveAsync());
    }

    [Fact]
    public async Task CatalogItemDelegatesSaveWhenBoundWithoutChangingValueEquality()
    {
        var item = new CatalogItem("entry", "Entry", CatalogItemKind.File);
        using var cancellation = new CancellationTokenSource();
        CatalogItem? saved = null;
        CancellationToken observed = default;
        var bound = item.BindSave((current, token) =>
        {
            saved = current;
            observed = token;
            return Task.CompletedTask;
        });

        Assert.Same(item, bound);
        await ((ICatalogObject)bound).SaveAsync(cancellation.Token);

        Assert.Same(item, saved);
        Assert.Equal(cancellation.Token, observed);
        Assert.Equal(item, bound);
        Assert.Equal(item.GetHashCode(), bound.GetHashCode());
        Assert.Equal(item, bound with { });
    }
}
