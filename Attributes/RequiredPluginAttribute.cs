using System;

namespace SkyCD.SDK.Attributes;

/// <summary>Declares an installed plugin that must be enabled before this plugin can run.</summary>
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class RequiredPluginAttribute(string pluginId) : Attribute
{
    /// <summary>The required plugin's stable identifier.</summary>
    public string PluginId { get; } = pluginId;
}
