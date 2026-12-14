using SkyCD.SDK.Capabilities.ArtificialIntelligence;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class AIResponseTests
{
    [Fact]
    public void TextOnlyResponseOmitsAttachments()
    {
        Assert.Null(new AIResponse("Hello").Files);
    }

    [Fact]
    public void ResponseCanCarryAttachments()
    {
        var file = new AttachedFile("image/png", new byte[] { 137, 80, 78, 71 }, "preview.png");
        var response = new AIResponse("Preview", [file]);
        Assert.Same(file, Assert.Single(response.Files!));
    }
}
