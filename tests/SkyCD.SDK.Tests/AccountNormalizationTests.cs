using SkyCD.SDK.Capabilities.Accounts;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class AccountNormalizationTests
{
    [Theory]
    [InlineData(" Microsoft 365 – Family ", "provider:plan:microsoft-365-family")]
    [InlineData(" --- ", "provider:plan:unnamed")]
    public void BuildIdNormalizesTheProductSuffix(string product, string expected) =>
        Assert.Equal(expected, AccountNormalization.BuildId("provider", "plan", product));

    [Theory]
    [InlineData(" P1 ", "Plan One")]
    [InlineData(" Custom Plan ", "Custom Plan")]
    [InlineData(null, "Unknown plan")]
    public void ResolveNameUsesKnownLabelsAndPreservesUnmappedNames(string? product, string expected) =>
        Assert.Equal(expected, AccountNormalization.ResolveName(product,
            new Dictionary<string, string> { ["P1"] = "Plan One" }, "plan"));
}
