using System;

namespace SkyCD.SDK.Capabilities.ArtificialIntelligence.Exceptions;

/// <summary>The AI agent could not start.</summary>
public sealed class AiAgentNotStartedException(Exception? inner = null)
    : AiGenerationException("The AI agent could not start.", inner);
