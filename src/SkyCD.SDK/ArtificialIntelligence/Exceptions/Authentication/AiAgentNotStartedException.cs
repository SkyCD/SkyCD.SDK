using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions.Authentication;

/// <summary>The AI agent could not start.</summary>
public sealed class AiAgentNotStartedException(Exception? inner = null)
    : AiGenerationException("The AI agent could not start.", inner);
