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
        Assert.Equal("skycd.example_model", registration.Key);
        Assert.Equal(typeof(TestExampleModel), registration.Value);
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

    private sealed class TestPropertyModelProvider : ICatalogPropertyModelProvider
    {
        public IDictionary<string, Type> PropertyModels { get; } =
            new Dictionary<string, Type>
            {
                ["skycd.example_model"] = typeof(TestExampleModel)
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
