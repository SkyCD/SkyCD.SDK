namespace SkyCD.SDK.Capabilities.Provisioning;

/// <summary>
/// The service container of one plugin, handed to a <see cref="IRequiredPluginConsumer"/>. It holds only
/// what that plugin publishes, so the package graph decides which provider a consumer talks to.
/// </summary>
public interface IPluginServiceContainer
{
    /// <summary>Returns the plugin's service for the requested contract, or <see langword="null"/>.</summary>
    TService? GetService<TService>()
        where TService : class;

    /// <summary>Returns the service matching the requested type and provider-defined key, if available.</summary>
    TService? GetService<TService>(string key)
        where TService : class => null;
}
