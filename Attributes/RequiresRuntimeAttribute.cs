using System;
using SkyCD.SDK.Services;

namespace SkyCD.SDK.Attributes;

/// <summary>Declares a runtime that SkyCD must resolve before activating this plugin package.</summary>
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class RequiresRuntimeAttribute(
    RuntimeKind runtime, string? minimumVersion = null, string? maximumVersionExclusive = null) : Attribute
{
    /// <summary>The required runtime.</summary>
    public RuntimeKind Runtime { get; } = runtime;

    /// <summary>The optional inclusive lower version bound.</summary>
    public string? MinimumVersion { get; } = minimumVersion;

    /// <summary>The optional exclusive upper version bound.</summary>
    public string? MaximumVersionExclusive { get; } = maximumVersionExclusive;
}
