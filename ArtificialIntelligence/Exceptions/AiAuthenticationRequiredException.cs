using System;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions;

/// <summary>The AI service requires authentication.</summary>
public sealed class AiAuthenticationRequiredException(Exception? inner = null)
    : AiGenerationException("The AI service requires authentication.", inner);
