using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions.Connection;

/// <summary>The AI request timed out.</summary>
public sealed class AiTimedOutException(Exception? inner = null)
    : AiGenerationException("The AI request timed out.", inner);
