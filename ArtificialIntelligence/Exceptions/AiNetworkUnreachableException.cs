using System;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions;

/// <summary>The AI service could not be reached.</summary>
public sealed class AiNetworkUnreachableException(Exception? inner = null)
    : AiGenerationException("The AI service could not be reached.", inner);
