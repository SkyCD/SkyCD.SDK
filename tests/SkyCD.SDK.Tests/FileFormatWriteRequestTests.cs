using System.IO;
using SkyCD.SDK.Capabilities.FileFormats;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class FileFormatWriteRequestTests
{
    [Fact]
    public void InputOrderPreservationIsAnExplicitOptIn()
    {
        using var target = new MemoryStream();
        var standard = new FileFormatWriteRequest { Target = target, FormatId = "test", Payload = new object() };
        var ordered = new FileFormatWriteRequest
        {
            Target = target,
            FormatId = "test",
            Payload = new object(),
            PreserveInputOrder = true
        };

        Assert.False(standard.PreserveInputOrder);
        Assert.True(ordered.PreserveInputOrder);
    }
}
