using SkyCD.SDK.Capabilities.Sources.RemoteCatalog;
using Xunit;
using SkyCD.SDK.Capabilities.Sources.RemoteCatalog.Exceptions;

namespace SkyCD.SDK.Tests;

public sealed class RemoteCatalogContractTests
{
    [Fact]
    public void ConnectionExceptionUsesEnglishDefaultForEachScheme()
    {
        RemoteCatalogMessages.Provider = null;

        Assert.Equal("Could not connect to the FTP server example.org:21.",
            new RemoteConnectionException("ftp", "example.org:21").Message);
        Assert.Equal("Could not connect to the SMB server example.org.",
            new RemoteConnectionException("smb", "example.org").Message);
        Assert.Equal("Could not connect to the WebDAV server example.org.",
            new RemoteConnectionException("webdav", "example.org").Message);
        Assert.Equal("Could not connect to the SFTP server example.org:22.",
            new RemoteConnectionException("sftp", "example.org:22").Message);
    }

    [Fact]
    public void ConnectionExceptionAppendsDetail()
    {
        RemoteCatalogMessages.Provider = null;

        var exception = new RemoteConnectionException("ftp", "example.org", null, " (timeout)");

        Assert.Equal("Could not connect to the FTP server example.org. (timeout)", exception.Message);
    }

    [Fact]
    public void AuthenticationExceptionUsesSchemeSpecificText()
    {
        RemoteCatalogMessages.Provider = null;

        Assert.Equal("FTP authentication failed. Check the user name and password.",
            new RemoteAuthenticationException("ftp").Message);
        Assert.Equal("SFTP authentication failed. Check the user name and password.",
            new RemoteAuthenticationException("sftp").Message);
    }

    [Fact]
    public void HostProviderSuppliesLocalizedText()
    {
        try
        {
            RemoteCatalogMessages.Provider = new RecordingMessageProvider();

            var exception = new RemoteAuthenticationException("sftp");

            Assert.Equal("host:core.text.RemoteAuthenticationFailed:SFTP", exception.Message);
        }
        finally
        {
            RemoteCatalogMessages.Provider = null;
        }
    }

    [Fact]
    public void NullProviderRestoresTheEnglishDefaults()
    {
        RemoteCatalogMessages.Provider = new RecordingMessageProvider();
        RemoteCatalogMessages.Provider = null;

        Assert.Equal("FTP authentication failed. Check the user name and password.",
            new RemoteAuthenticationException("ftp").Message);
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
        var credentials = new RemoteCredentials(
            "user", "p@ssw0rd", false, RemoteAuthMethod.PrivateKey, "/keys/id", "key-passphrase", "DOMAIN");

        var text = credentials.ToString();

        Assert.DoesNotContain("p@ssw0rd", text);
        Assert.DoesNotContain("key-passphrase", text);
        Assert.Contains("user=user", text);
    }

    [Fact]
    public void LocationDefaultsToPlaintext()
    {
        var location = new RemoteLocation("ftp", "example.org", 21, "/", "ftp://example.org/");

        Assert.Equal(RemoteTlsMode.Off, location.TlsMode);
    }

    private sealed class RecordingMessageProvider : IRemoteCatalogMessageProvider
    {
        public string Get(string key) => $"host:{key}";

        public string Format(string key, params object?[] arguments) =>
            $"host:{key}:{string.Join(',', arguments)}";
    }
}
