using System.Collections.Generic;
using System.Linq;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Capabilities.Provisioning;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class RequiredPluginCapabilityConsumerTests
{
    [Fact]
    public void Consumer_NamesItsProvider()
    {
        var consumer = new ConsumerCapability();

        Assert.Equal("test.provider", consumer.ProviderId);
    }

    [Fact]
    public void Consumer_ResolvesTheProviderCapability()
    {
        var provider = new ProviderCapability();
        var consumer = new ConsumerCapability();

        consumer.InitializeRequiredProvider(new CapabilityProvider([provider]));

        Assert.Same(provider, consumer.Received);
    }

    [Fact]
    public void Consumer_AcceptsAnAbsentProvider()
    {
        var consumer = new ConsumerCapability();

        consumer.InitializeRequiredProvider(null);

        Assert.Null(consumer.Received);
    }

    private interface IProviderCapability : IPluginCapability;

    private sealed class ProviderCapability : IProviderCapability;

    private sealed class CapabilityProvider : IPluginCapabilityProvider
    {
        private readonly IReadOnlyList<IPluginCapability> capabilities;

        public CapabilityProvider(IReadOnlyList<IPluginCapability> capabilities) => this.capabilities = capabilities;

        public TCapability? GetCapability<TCapability>()
            where TCapability : class, IPluginCapability =>
            capabilities.OfType<TCapability>().FirstOrDefault();
    }

    private sealed class ConsumerCapability : IRequiredPluginCapabilityConsumer
    {
        public string ProviderId => "test.provider";

        public IProviderCapability? Received { get; private set; }

        public void InitializeRequiredProvider(IPluginCapabilityProvider? provider) =>
            Received = provider?.GetCapability<IProviderCapability>();
    }
}
