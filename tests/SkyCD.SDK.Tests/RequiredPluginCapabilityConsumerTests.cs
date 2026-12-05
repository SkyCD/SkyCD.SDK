using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Capabilities.Provisioning;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class RequiredPluginCapabilityConsumerTests
{
    [Fact]
    public void Consumer_ReceivesTheProviderCapability()
    {
        var provider = new ProviderCapability();
        IRequiredPluginCapabilityConsumer<IProviderCapability> consumer = new ConsumerCapability();

        consumer.InitializeRequiredCapability(provider);

        Assert.Same(provider, ((ConsumerCapability)consumer).Received);
    }

    [Fact]
    public void Consumer_AcceptsAnAbsentProvider()
    {
        IRequiredPluginCapabilityConsumer<IProviderCapability> consumer = new ConsumerCapability();

        consumer.InitializeRequiredCapability(null);

        Assert.Null(((ConsumerCapability)consumer).Received);
    }

    private interface IProviderCapability : IPluginCapability;

    private sealed class ProviderCapability : IProviderCapability;

    private sealed class ConsumerCapability : IRequiredPluginCapabilityConsumer<IProviderCapability>
    {
        public IProviderCapability? Received { get; private set; }

        public void InitializeRequiredCapability(IProviderCapability? capability) => Received = capability;
    }
}
