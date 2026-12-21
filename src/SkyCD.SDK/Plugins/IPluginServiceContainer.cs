using SkyCD.SDK.Attributes;

namespace SkyCD.SDK.Plugins;

/// <summary>
/// Service lookup scoped to the enabled plugins declared by the consumer's assembly through
/// <see cref="SkyCD.SDK.Attributes.RequiredPluginAttribute"/>. Request this container in a plugin
/// constructor and resolve services when performing work, after plugin discovery and activation.
/// If several dependencies publish the same service, the first declared matching dependency supplies it.
/// </summary>
public interface IPluginServiceContainer
{
    /// <summary>Returns a dependency's published service for the requested contract, or <see langword="null"/>.</summary>
    TService? GetService<TService>()
        where TService : class;

    /// <summary>Returns the instance registered under the provider-defined key, if available.</summary>
    object? GetService(string key) => null;
}
