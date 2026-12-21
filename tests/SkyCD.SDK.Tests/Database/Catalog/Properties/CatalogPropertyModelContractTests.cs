using System;
using System.Collections.Generic;
using SkyCD.SDK.Database.Catalog.Properties;
using Xunit;

namespace SkyCD.SDK.Tests.Database.Catalog.Properties;

public sealed class CatalogPropertyModelContractTests
{
    [Fact]
    public void ProviderExposesRegisteredPropertyModels()
    {
        ICatalogPropertyModelProviderCapability provider = new TestPropertyModelProvider();
        var itemRegistration = Assert.Single(provider.ItemPropertyModels);
        Assert.Equal("skycd.example_model", itemRegistration.Key);
        Assert.Equal(typeof(TestExampleModel), itemRegistration.Value);
        var catalogRegistration = Assert.Single(provider.CatalogPropertyModels);
        Assert.Equal("skycd.example_catalog_model", catalogRegistration.Key);
        Assert.Equal(typeof(TestExampleModel), catalogRegistration.Value);
    }

    [Fact]
    public void ModelReadHookUsesTheDocumentedSignature()
    {
        var method = typeof(TestExampleModel).GetMethod(
            "TryParse",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        Assert.NotNull(method);
        Assert.Equal(typeof(bool), method!.ReturnType);
        var parameters = method.GetParameters();
        Assert.Equal(2, parameters.Length);
        Assert.Equal(typeof(object), parameters[0].ParameterType);
        Assert.Equal(typeof(TestExampleModel).MakeByRefType(), parameters[1].ParameterType);
    }

    private sealed class TestPropertyModelProvider : ICatalogPropertyModelProviderCapability
    {
        public IDictionary<string, Type> ItemPropertyModels { get; } =
            new Dictionary<string, Type>
            {
                ["skycd.example_model"] = typeof(TestExampleModel)
            };

        public IDictionary<string, Type> CatalogPropertyModels { get; } =
            new Dictionary<string, Type>
            {
                ["skycd.example_catalog_model"] = typeof(TestExampleModel)
            };
    }

    private sealed class TestExampleModel
    {
        public string? Name { get; init; }

        public static bool TryParse(object? stored, out TestExampleModel model)
        {
            model = new TestExampleModel();
            return stored is null;
        }
    }
}
