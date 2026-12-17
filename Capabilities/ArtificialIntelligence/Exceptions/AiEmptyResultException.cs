using System;

namespace SkyCD.SDK.Capabilities.ArtificialIntelligence.Exceptions;

/// <summary>The AI service returned no usable text.</summary>
public sealed class AiEmptyResultException(Exception? inner = null)
    : AiGenerationException("The AI service returned no usable text.", inner);
