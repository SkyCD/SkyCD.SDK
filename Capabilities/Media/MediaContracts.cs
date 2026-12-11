using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Operation completion fraction, from zero to one.</summary>
public sealed record MediaProgress(double Fraction);
/// <summary>A data artifact described by MIME type, independent of UI and persistence.</summary>
public sealed record MediaPreviewArtifact(string ContentType, ReadOnlyMemory<byte> Data);
