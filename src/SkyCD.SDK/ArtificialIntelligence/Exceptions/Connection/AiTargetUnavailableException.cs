using System;
using SkyCD.SDK.ArtificialIntelligence.Exceptions;

namespace SkyCD.SDK.ArtificialIntelligence.Exceptions.Connection;

/// <summary>The selected AI service is unavailable.</summary>
public sealed class AiTargetUnavailableException(Exception? inner = null)
    : AiGenerationException("The selected AI service is unavailable.", inner);
