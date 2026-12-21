using System;
using System.Linq;
using SkyCD.SDK.Catalog;
using SkyCD.SDK.Catalog.Exceptions;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogQueryExtensionsTests
{
    [Fact]
    public void ToAsyncEnumerableRejectsSynchronousQueries()
    {
        var query = Array.Empty<CatalogItem>().AsQueryable();

        Assert.Throws<CatalogQueryAsyncEnumerationNotSupportedException>(() => query.ToAsyncEnumerable());
    }
}
