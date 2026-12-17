using System;

namespace SkyCD.SDK.Capabilities.ArtificialIntelligence.Exceptions;

/// <summary>The selected AI service is unavailable.</summary>
public sealed class AiTargetUnavailableException(Exception? inner = null)
    : AiGenerationException("The selected AI service is unavailable.", inner);
