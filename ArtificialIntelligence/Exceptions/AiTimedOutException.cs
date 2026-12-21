using System;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions;

/// <summary>The AI request timed out.</summary>
public sealed class AiTimedOutException(Exception? inner = null)
    : AiGenerationException("The AI request timed out.", inner);
