using System;
using SkyCD.SDK.Capabilities.ArtificialIntelligence;
using Xunit;
using SkyCD.SDK.Capabilities.ArtificialIntelligence.Exceptions;

namespace SkyCD.SDK.Tests;

public sealed class AiGenerationExceptionTests
{
    [Fact]
    public void TypedFailureKeepsTheCauseAndUsesAFixedMessage()
    {
        var inner = new InvalidOperationException("private diagnostic");
        var exception = new AiAuthenticationRequiredException(inner);

        Assert.Equal("The AI service requires authentication.", exception.Message);
        Assert.Same(inner, exception.InnerException);
        Assert.IsAssignableFrom<AiGenerationException>(exception);
    }
}
