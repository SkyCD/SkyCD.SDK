using System.Collections.Generic;
using System.Linq;
using SkyCD.SDK.Capabilities.Provisioning;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class RequiredPluginConsumerTests
{
    [Fact]
    public void Consumer_NamesItsProvider()
    {
        var consumer = new ConsumerCapability();

        Assert.Equal("test.provider", consumer.ProviderId);
    }

    [Fact]
    public void Consumer_ResolvesTheProviderService()
    {
        var service = new ProviderService();
        var consumer = new ConsumerCapability();

        consumer.InitializeRequiredPlugin(new ProviderContainer([service]));

        Assert.Same(service, consumer.Received);
    }

    [Fact]
    public void Consumer_AcceptsAnAbsentProvider()
    {
        var consumer = new ConsumerCapability();

        consumer.InitializeRequiredPlugin(null);

        Assert.Null(consumer.Received);
    }

    private interface IProviderContract;

    private sealed class ProviderService : IProviderContract;

    private sealed class ProviderContainer(IReadOnlyList<object> services) : IPluginServiceContainer
    {
        public TService? GetService<TService>()
            where TService : class =>
            services.OfType<TService>().FirstOrDefault();
    }

    private sealed class ConsumerCapability : IRequiredPluginConsumer
    {
        public string ProviderId => "test.provider";

        public IProviderContract? Received { get; private set; }

        public void InitializeRequiredPlugin(IPluginServiceContainer? provider) =>
            Received = provider?.GetService<IProviderContract>();
    }
}
