using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions.Requests;

/// <summary>The AI service reported a usage or rate limit.</summary>
public sealed class AiRateLimitedException(Exception? inner = null)
    : AiGenerationException("The AI service reported a usage or rate limit.", inner);
