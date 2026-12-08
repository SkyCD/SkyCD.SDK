using System;
using System.Collections.Generic;
using System.Linq;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Capabilities.Storage;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class SettingsStorageContractTests
{
    [Fact]
    public void AppStorageRoundTripsDocumentsThroughTheContract()
    {
        var capability = new SettingsCapability(new InMemorySettingsStorage());
        var hosts = capability.TrustedHosts;

        hosts.Upsert("example.com:22", new Dictionary<string, object?>
        {
            ["fingerprint"] = "SHA256:abc",
            ["algorithm"] = "ssh-ed25519",
        });

        var record = hosts.Get("example.com:22");

        Assert.NotNull(record);
        Assert.Equal("example.com:22", record!.Id);
        Assert.Equal("SHA256:abc", record.Fields["fingerprint"]);

        hosts.Delete("example.com:22");
        Assert.Null(hosts.Get("example.com:22"));
        Assert.Empty(hosts.GetAll());
    }

    [Fact]
    public void CatalogAndApplicationStorageAreDistinctContractTypes()
    {
        Assert.False(typeof(IPluginDataStorage).IsAssignableFrom(typeof(IPluginStorageApi)));
        Assert.False(typeof(IPluginStorageApi).IsAssignableFrom(typeof(IPluginDataStorage)));
    }

    private sealed class SettingsCapability(IPluginDataStorage storage) : IPluginCapability
    {
        public IPluginCollection TrustedHosts { get; } = storage.OpenCollection("trusted-hosts");
    }

    private sealed class InMemorySettingsStorage : IPluginDataStorage
    {
        private readonly Dictionary<string, InMemoryCollection> collections = new(StringComparer.Ordinal);

        public IPluginTemporaryCollection CreateTemporaryCollection(string name) => new InMemoryCollection(name);

        public IPluginCollection OpenCollection(string name) =>
            collections.TryGetValue(name, out var existing)
                ? existing
                : collections[name] = new InMemoryCollection(name);
    }

    private sealed class InMemoryCollection : IPluginTemporaryCollection
    {
        private readonly Dictionary<string, IReadOnlyDictionary<string, object?>> documents =
            new(StringComparer.Ordinal);

        public InMemoryCollection(string name) => Name = name;

        public string Name { get; }

        public PluginDocumentRecord? Get(string id) =>
            documents.TryGetValue(id, out var fields) ? new PluginDocumentRecord(id, fields) : null;

        public IReadOnlyList<PluginDocumentRecord> GetAll() =>
            documents.Select(pair => new PluginDocumentRecord(pair.Key, pair.Value)).ToList();

        public void Upsert(string id, IReadOnlyDictionary<string, object?> fields) => documents[id] = fields;

        public void Delete(string id) => documents.Remove(id);

        public void Dispose() => documents.Clear();
    }
}
