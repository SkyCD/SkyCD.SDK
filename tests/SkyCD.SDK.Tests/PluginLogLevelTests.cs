using SkyCD.SDK.Capabilities.Logging;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class PluginLogLevelTests
{
    [Theory]
    [InlineData(0, PluginLogLevel.None)]
    [InlineData(1, PluginLogLevel.Critical)]
    [InlineData(2, PluginLogLevel.Error)]
    [InlineData(3, PluginLogLevel.Warning)]
    [InlineData(4, PluginLogLevel.Information)]
    [InlineData(5, PluginLogLevel.Debug)]
    [InlineData(6, PluginLogLevel.Trace)]
    public void NumericValuesMatchCli(int number, PluginLogLevel level) => Assert.Equal(number, (int)level);
}
