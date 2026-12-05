namespace SkyCD.SDK.Capabilities.Provisioning;

/// <summary>
/// The services of one provider plugin, handed to a <see cref="IRequiredPluginConsumer"/>. Contains only
/// what that plugin publishes, so the package graph decides which provider a consumer talks to.
/// </summary>
public interface IProviderServices
{
    /// <summary>Returns the provider's service for the requested contract, or <see langword="null"/>.</summary>
    TService? GetService<TService>()
        where TService : class;
}
