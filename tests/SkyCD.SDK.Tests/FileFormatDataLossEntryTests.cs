using System.Collections.Generic;
using SkyCD.SDK.Capabilities.FileFormats;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class FileFormatDataLossEntryTests
{
    [Fact]
    public void ContentsStateIsOptionalAndCanBeProvidedByTheHost()
    {
        var existing = new FileFormatDataLossEntry("id", null, "name", "Media", 0, null,
            new Dictionary<string, string?>());
        var unscanned = existing with { ContentsState = "NotScanned" };

        Assert.Null(existing.ContentsState);
        Assert.Equal("NotScanned", unscanned.ContentsState);
        Assert.Equal("contentsState", FileFormatDataLossFields.ContentsState);
    }
}
