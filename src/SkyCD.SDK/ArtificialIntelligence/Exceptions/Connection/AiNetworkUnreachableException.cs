using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions.Connection;

/// <summary>The AI service could not be reached.</summary>
public sealed class AiNetworkUnreachableException(Exception? inner = null)
    : AiGenerationException("The AI service could not be reached.", inner);
