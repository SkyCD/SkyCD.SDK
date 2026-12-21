using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions.Authentication;

/// <summary>The AI service requires authentication.</summary>
public sealed class AiAuthenticationRequiredException(Exception? inner = null)
    : AiGenerationException("The AI service requires authentication.", inner);
