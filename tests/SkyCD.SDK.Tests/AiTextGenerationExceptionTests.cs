using System;
using SkyCD.SDK.Capabilities.AiText;
using Xunit;

namespace SkyCD.SDK.Tests;

/// <summary>Issue #2563: AI failures travel with a machine-readable reason for actionable diagnostics.</summary>
public sealed class AiTextGenerationExceptionTests
{
    [Fact]
    public void KindTravelsWithTheException()
    {
        var inner = new InvalidOperationException("detail");
        var exception = new AiTextGenerationException(AiTextFailureKind.AuthenticationRequired,
            "the agent requires authentication", inner);

        Assert.Equal(AiTextFailureKind.AuthenticationRequired, exception.Kind);
        Assert.Equal("the agent requires authentication", exception.Message);
        Assert.Same(inner, exception.InnerException);
        Assert.IsAssignableFrom<InvalidOperationException>(exception);
    }

    [Fact]
    public void UnknownIsTheDefaultKind()
    {
        Assert.Equal(0, (int)AiTextFailureKind.Unknown);
    }
}
