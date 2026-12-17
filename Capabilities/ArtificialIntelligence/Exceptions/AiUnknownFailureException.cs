using System;

namespace SkyCD.SDK.Capabilities.ArtificialIntelligence.Exceptions;

/// <summary>The AI request failed.</summary>
public sealed class AiUnknownFailureException(Exception? inner = null)
    : AiGenerationException("The AI request failed.", inner);
