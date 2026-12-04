using System;
using System.IO;
using SkyCD.SDK.Capabilities.Sources.RemoteCatalog;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class SftpHostKeyTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "SkyCD.SDK.Tests", Guid.NewGuid().ToString("N"));

    private string StorePath => Path.Combine(directory, "sftp-known-hosts.json");

    [Fact]
    public void Find_EmptyStore_ReturnsNull()
    {
        var store = new SftpHostKeyStore(StorePath);

        Assert.Null(store.Find("example.com", 22));
    }

    [Fact]
    public void Trust_PersistsTheRecordAndMatchesHostCaseInsensitively()
    {
        var store = new SftpHostKeyStore(StorePath);
        store.Trust("Example.COM", 22, new SftpHostKeyInfo("SHA256:abc", "ssh-ed25519"));

        var record = new SftpHostKeyStore(StorePath).Find("example.com", 22);

        Assert.NotNull(record);
        Assert.Equal("SHA256:abc", record.Fingerprint);
        Assert.Equal("ssh-ed25519", record.KeyName);
        Assert.Equal(22, record.Port);
    }

    [Fact]
    public void Trust_SameEndpointTwice_ReplacesInsteadOfDuplicating()
    {
        var store = new SftpHostKeyStore(StorePath);
        store.Trust("example.com", 22, new SftpHostKeyInfo("SHA256:old", "ssh-rsa"));
        store.Trust("example.com", 22, new SftpHostKeyInfo("SHA256:new", "ssh-ed25519"));

        Assert.Equal("SHA256:new", store.Find("example.com", 22)?.Fingerprint);
        Assert.True(store.Remove("example.com", 22));
        Assert.Null(store.Find("example.com", 22));
    }

    [Fact]
    public void Find_DoesNotMatchOtherPortsOrHosts()
    {
        var store = new SftpHostKeyStore(StorePath);
        store.Trust("example.com", 22, new SftpHostKeyInfo("SHA256:abc", "ssh-rsa"));

        Assert.Null(store.Find("example.com", 2222));
        Assert.Null(store.Find("other.com", 22));
    }

    [Fact]
    public void Evaluate_UnknownTrustedAndChangedFollowTheStore()
    {
        var service = new SftpHostKeyService(
            new SftpHostKeyStore(StorePath),
            (_, _, _) => new SftpHostKeyInfo("SHA256:probe", "ssh-ed25519"));

        Assert.Equal(SftpHostKeyState.Unknown, service.Evaluate("example.com", 22, "SHA256:abc"));

        service.Trust("example.com", 22, new SftpHostKeyInfo("SHA256:abc", "ssh-rsa"));
        Assert.Equal(SftpHostKeyState.Trusted, service.Evaluate("example.com", 22, "SHA256:abc"));
        Assert.Equal(SftpHostKeyState.Changed, service.Evaluate("example.com", 22, "SHA256:other"));
    }

    [Fact]
    public void FetchHostKey_ReturnsThePresentedKeyWithoutPersistingTrust()
    {
        var presented = new SftpHostKeyInfo("SHA256:probe", "ssh-ed25519");
        var service = new SftpHostKeyService(new SftpHostKeyStore(StorePath), (_, _, _) => presented);

        var fetched = service.FetchHostKey("example.com", 22, default);

        Assert.Same(presented, fetched);
        Assert.Equal(SftpHostKeyState.Unknown, service.Evaluate("example.com", 22, "SHA256:probe"));
    }

    [Fact]
    public void FtpPathNormalizationCollapsesDotSegments()
    {
        Assert.Equal("/pub/docs", FtpPath.Normalize("/pub/./docs/../docs/"));
        Assert.Equal("/", FtpPath.Normalize(null));
        Assert.Equal("/pub/docs/file.txt", FtpPath.Combine("/pub/docs", "file.txt"));
        Assert.Equal("/other/file.txt", FtpPath.Combine("/pub/docs", "/other/file.txt"));
        Assert.Equal("SHA256:abc", SftpHostKeyInfo.FormatFingerprint("abc"));
    }

    public void Dispose()
    {
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
