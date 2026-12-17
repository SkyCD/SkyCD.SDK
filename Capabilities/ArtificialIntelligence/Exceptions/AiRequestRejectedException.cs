using System;

namespace SkyCD.SDK.Capabilities.ArtificialIntelligence.Exceptions;

/// <summary>The AI service rejected the request.</summary>
public sealed class AiRequestRejectedException(Exception? inner = null)
    : AiGenerationException("The AI service rejected the request.", inner);
