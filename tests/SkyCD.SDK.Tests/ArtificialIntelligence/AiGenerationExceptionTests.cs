using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;
using Xunit;

namespace SkyCD.SDK.Tests.ArtificialIntelligence;

public sealed class AiGenerationExceptionTests
{
    [Fact]
    public void TypedFailureKeepsTheCauseAndUsesAFixedMessage()
    {
        var inner = new InvalidOperationException("private diagnostic");
        var exception = new AiTargetUnavailableException(inner);

        Assert.Equal("The selected AI service is unavailable.", exception.Message);
        Assert.Same(inner, exception.InnerException);
        Assert.IsAssignableFrom<AiGenerationException>(exception);
    }
}
