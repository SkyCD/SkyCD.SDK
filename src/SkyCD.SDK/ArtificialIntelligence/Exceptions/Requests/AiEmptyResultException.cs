using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions.Requests;

/// <summary>The AI service returned no usable text.</summary>
public sealed class AiEmptyResultException(Exception? inner = null)
    : AiGenerationException("The AI service returned no usable text.", inner);
