using System;

namespace SkyCD.SDK.Capabilities.Provisioning;

/// <summary>Exports a public instance method of a plugin capability as a keyed delegate.</summary>
/// <param name="key">The provider-defined key used by consumers.</param>
/// <param name="methodName">The name of the public instance method to bind.</param>
/// <param name="delegateType">The concrete delegate type used for registration and lookup.</param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class NamedServiceAttribute(string key, string methodName, Type delegateType) : Attribute
{
    /// <summary>Gets the key used to resolve the service from the provider's container.</summary>
    public string Key { get; } = key;

    /// <summary>Gets the method name on the capability instance.</summary>
    public string MethodName { get; } = methodName;

    /// <summary>Gets the service's delegate type.</summary>
    public Type DelegateType { get; } = delegateType;
}
