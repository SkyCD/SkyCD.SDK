using SkyCD.SDK.Sources.Live.Connection;
using SkyCD.SDK.Sources.Live.Exceptions.Authentication;
using SkyCD.SDK.Sources.Live.Exceptions.Connection;
using SkyCD.SDK.Sources.Live.Localization;
using Xunit;

namespace SkyCD.SDK.Tests.Sources.Live;

public sealed class LiveSourceSessionContractTests
{
    [Fact]
    public void ConnectionExceptionUsesEnglishDefaultForEachScheme()
    {
        LiveSourceMessages.Provider = null;

        Assert.Equal("Could not connect to the FTP server example.org:21.",
            new LiveSourceConnectionException("ftp", "example.org:21").Message);
        Assert.Equal("Could not connect to the SMB server example.org.",
            new LiveSourceConnectionException("smb", "example.org").Message);
        Assert.Equal("Could not connect to the WebDAV server example.org.",
            new LiveSourceConnectionException("webdav", "example.org").Message);
        Assert.Equal("Could not connect to the SFTP server example.org:22.",
            new LiveSourceConnectionException("sftp", "example.org:22").Message);
    }

    [Fact]
    public void ConnectionExceptionAppendsDetail()
    {
        LiveSourceMessages.Provider = null;

        var exception = new LiveSourceConnectionException("ftp", "example.org", null, " (timeout)");

        Assert.Equal("Could not connect to the FTP server example.org. (timeout)", exception.Message);
    }

    [Fact]
    public void AuthenticationExceptionUsesSchemeSpecificText()
    {
        LiveSourceMessages.Provider = null;

        Assert.Equal("FTP authentication failed. Check the user name and password.",
            new LiveSourceAuthenticationException("ftp").Message);
        Assert.Equal("SFTP authentication failed. Check the user name and password.",
            new LiveSourceAuthenticationException("sftp").Message);
    }

    [Fact]
    public void HostProviderSuppliesLocalizedText()
    {
        try
        {
            LiveSourceMessages.Provider = new RecordingMessageProvider();

            var exception = new LiveSourceAuthenticationException("sftp");

            Assert.Equal("host:core.text.RemoteAuthenticationFailed:SFTP", exception.Message);
        }
        finally
        {
            LiveSourceMessages.Provider = null;
        }
    }

    [Fact]
    public void NullProviderRestoresTheEnglishDefaults()
    {
        LiveSourceMessages.Provider = new RecordingMessageProvider();
        LiveSourceMessages.Provider = null;

        Assert.Equal("FTP authentication failed. Check the user name and password.",
            new LiveSourceAuthenticationException("ftp").Message);
    }

    [Theory]
    [InlineData("ftp://user:secret@host/path", "ftp://user:***@host/path")]
    [InlineData("password=hunter2", "password=***")]
    [InlineData("", "")]
    public void SecretSanitizerMasksCredentials(string input, string expected) =>
        Assert.Equal(expected, SecretSanitizer.Sanitize(input));

    [Fact]
    public void CredentialsToStringNeverContainsSecrets()
    {
        var credentials = new LiveSourceCredentials(
            "user", "p@ssw0rd", false, LiveSourceAuthMethod.PrivateKey, "/keys/id", "key-passphrase", "DOMAIN");

        var text = credentials.ToString();

        Assert.DoesNotContain("p@ssw0rd", text);
        Assert.DoesNotContain("key-passphrase", text);
        Assert.Contains("user=user", text);
    }

    [Fact]
    public void LocationDefaultsToPlaintext()
    {
        var location = new LiveSourceLocation("ftp", "example.org", 21, "/", "ftp://example.org/");

        Assert.Equal(LiveSourceTlsMode.Off, location.TlsMode);
    }

    private sealed class RecordingMessageProvider : ILiveSourceMessageProvider
    {
        public string Get(string key) => $"host:{key}";

        public string Format(string key, params object?[] arguments) =>
            $"host:{key}:{string.Join(',', arguments)}";
    }
}
