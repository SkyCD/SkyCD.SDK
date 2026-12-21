using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;
using SkyCD.SDK.ArtificialIntelligence.Exceptions.Authentication;
using Xunit;

namespace SkyCD.SDK.Tests.ArtificialIntelligence;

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
