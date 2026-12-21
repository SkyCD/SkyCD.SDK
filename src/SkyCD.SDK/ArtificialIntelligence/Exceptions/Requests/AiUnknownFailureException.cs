using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions.Requests;

/// <summary>The AI request failed.</summary>
public sealed class AiUnknownFailureException(Exception? inner = null)
    : AiGenerationException("The AI request failed.", inner);
