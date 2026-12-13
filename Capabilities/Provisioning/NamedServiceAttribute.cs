using System;

namespace SkyCD.SDK.Capabilities.Provisioning;

/// <summary>Registers a plugin capability instance under a name in its plugin's service container.</summary>
/// <param name="key">The provider-defined key used by consumers.</param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class NamedServiceAttribute(string key) : Attribute
{
    /// <summary>Gets the key used to resolve the service from the provider's container.</summary>
    public string Key { get; } = key;
}
