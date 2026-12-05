using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Ai;
using SkyCD.SDK.Capabilities.AiText;
using Xunit;

namespace SkyCD.SDK.Tests;

/// <summary>
/// Issue #2562: targets carry optional artwork so consumers can show a recognizable icon
/// without changing the stable three-argument construction existing plugins use.
/// </summary>
public sealed class AiTargetBrandTests
{
    [Fact]
    public void TextTargetDefaultsToNeutralArtwork()
    {
        var target = new AiTextTarget("agent", "Gemini CLI · ACP", "cloud");

        Assert.Null(target.Brand);
        Assert.Null(target.IconPaths);
    }

    [Fact]
    public void TextTargetCarriesOptionalArtwork()
    {
        var target = new AiTextTarget("agent", "Gemini CLI · ACP", "cloud")
        {
            Brand = "google",
            IconPaths = ["M0 0h10v10H0z"]
        };

        Assert.Equal("google", target.Brand);
        Assert.Equal(["M0 0h10v10H0z"], target.IconPaths);
    }

    [Fact]
    public void TextTargetQualificationKeepsArtwork()
    {
        var target = new AiTextTarget("agent", "Gemini CLI · ACP", "cloud")
        {
            Brand = "google",
            IconPaths = ["M0 0h10v10H0z"]
        };

        var qualified = target with { Id = "skycd.ai-description/agent" };

        Assert.Equal("google", qualified.Brand);
        Assert.Equal(["M0 0h10v10H0z"], qualified.IconPaths);
    }

    [Fact]
    public void GenerationTargetDefaultsToNeutralArtwork()
    {
        var target = new AiGenerationTarget("agent", "Gemini CLI · ACP", "cloud",
            ["text/plain"], ["text/plain"]);

        Assert.Null(target.Brand);
        Assert.Null(target.IconPaths);
    }

    [Fact]
    public void GenerationTargetCarriesOptionalArtwork()
    {
        var target = new AiGenerationTarget("agent", "Gemini CLI · ACP", "cloud",
            ["text/plain"], ["text/plain"])
        {
            Brand = "google",
            IconPaths = new List<string> { "M0 0h10v10H0z" }
        };

        Assert.Equal("google", target.Brand);
        Assert.Equal(["M0 0h10v10H0z"], target.IconPaths);
    }
}
