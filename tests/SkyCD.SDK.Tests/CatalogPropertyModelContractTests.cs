using System;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Capabilities.Catalog;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogPropertyModelContractTests
{
    [Fact]
    public void ProviderExposesRegisteredPropertyModels()
    {
        ICatalogPropertyModelProvider provider = new TestPropertyModelProvider();
        var registration = Assert.Single(provider.PropertyModels);
        Assert.Equal("skycd.item_location", registration.PropertyName);
        Assert.Equal(typeof(TestLocationModel), registration.ModelType);
    }

    [Fact]
    public void ModelReadHookUsesTheDocumentedSignature()
    {
        var method = typeof(TestLocationModel).GetMethod(
            "TryParse",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        Assert.NotNull(method);
        Assert.Equal(typeof(bool), method!.ReturnType);
        var parameters = method.GetParameters();
        Assert.Equal(2, parameters.Length);
        Assert.Equal(typeof(object), parameters[0].ParameterType);
        Assert.Equal(typeof(TestLocationModel).MakeByRefType(), parameters[1].ParameterType);
    }

    private sealed class TestPropertyModelProvider : ICatalogPropertyModelProvider
    {
        public IReadOnlyCollection<CatalogPropertyModel> PropertyModels { get; } =
        [
            new("skycd.item_location", typeof(TestLocationModel))
        ];
    }

    private sealed class TestLocationModel
    {
        public string? Name { get; init; }

        public static bool TryParse(object? stored, out TestLocationModel model)
        {
            model = new TestLocationModel();
            return stored is null;
        }
    }
}
