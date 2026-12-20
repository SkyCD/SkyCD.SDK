using System;
using System.Linq;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Extensions;
using Xunit;
using SkyCD.SDK.Extensions.Exceptions;
using SkyCD.SDK.Models;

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
