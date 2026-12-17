using System;

namespace SkyCD.SDK.Services.Exceptions;

/// <summary>The desktop host could not resolve the requested plugin icon.</summary>
public sealed class PluginIconResolutionException(string icon)
    : InvalidOperationException($"Could not resolve plugin icon '{icon}'.");
