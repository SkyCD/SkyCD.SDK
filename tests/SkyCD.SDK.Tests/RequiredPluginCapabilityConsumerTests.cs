using System;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Capabilities.Provisioning;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class RequiredPluginCapabilityConsumerTests
{
    [Fact]
    public void Consumer_NamesItsProviderAndCapability()
    {
        var consumer = new ConsumerCapability();

        Assert.Equal("test.provider", consumer.ProviderId);
        Assert.Equal(typeof(IProviderCapability), consumer.CapabilityType);
    }

    [Fact]
    public void Consumer_ReceivesTheProviderCapability()
    {
        var provider = new ProviderCapability();
        var consumer = new ConsumerCapability();

        consumer.InitializeRequiredCapability(provider);

        Assert.Same(provider, consumer.Received);
    }

    [Fact]
    public void Consumer_AcceptsAnAbsentProvider()
    {
        var consumer = new ConsumerCapability();

        consumer.InitializeRequiredCapability(null);

        Assert.Null(consumer.Received);
    }

    private interface IProviderCapability : IPluginCapability;

    private sealed class ProviderCapability : IProviderCapability;

    private sealed class ConsumerCapability : IRequiredPluginCapabilityConsumer
    {
        public string ProviderId => "test.provider";

        public Type CapabilityType => typeof(IProviderCapability);

        public IPluginCapability? Received { get; private set; }

        public void InitializeRequiredCapability(IPluginCapability? capability) => Received = capability;
    }
}
