using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions.Requests;

/// <summary>The AI service rejected the request.</summary>
public sealed class AiRequestRejectedException(Exception? inner = null)
    : AiGenerationException("The AI service rejected the request.", inner);
