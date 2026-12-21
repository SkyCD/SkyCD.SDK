using System;
using System.Linq;
using SkyCD.SDK.Catalog.Items;
using SkyCD.SDK.Catalog.Queries;
using SkyCD.SDK.Catalog.Queries.Exceptions;
using Xunit;

namespace SkyCD.SDK.Tests.Catalog.Queries;

public sealed class CatalogQueryExtensionsTests
{
    [Fact]
    public void ToAsyncEnumerableRejectsSynchronousQueries()
    {
        var query = Array.Empty<CatalogItem>().AsQueryable();

        Assert.Throws<CatalogQueryAsyncEnumerationNotSupportedException>(() => query.ToAsyncEnumerable());
    }
}
