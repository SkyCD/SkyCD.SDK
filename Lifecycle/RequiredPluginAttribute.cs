using System;

namespace SkyCD.SDK.Lifecycle;

/// <summary>Declares an installed plugin that must be enabled before this plugin can run.</summary>
[Obsolete("Use the corresponding attribute in SkyCD.SDK.Attributes.")]
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class RequiredPluginAttribute(string pluginId) : Attribute
{
    /// <summary>The required plugin's stable identifier.</summary>
    public string PluginId { get; } = pluginId;
}
