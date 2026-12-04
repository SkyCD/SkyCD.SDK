using System;
using System.Collections.Generic;
using System.Linq;
using SkyCD.SDK.Capabilities.Storage;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class PluginAppStorageContractTests
{
    [Fact]
    public void AppStorageRoundTripsDocumentsThroughTheContract()
    {
        var storage = new InMemoryAppStorage();
        var hosts = storage.OpenCollection("trusted-hosts");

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
    public void ConsumerReceivesApplicationScopedApiForProcessLifetime()
    {
        var capability = new StorageConsumer();
        var storage = new InMemoryAppStorage();

        capability.InitializeAppStorage(storage);
        capability.InitializeStorage(storage);

        Assert.Same(storage, capability.Application);
        Assert.Same(storage, capability.Catalog);
    }

    [Fact]
    public void CatalogAndApplicationStorageAreDistinctContractTypes()
    {
        Assert.False(typeof(IPluginAppStorageApi).IsAssignableFrom(typeof(IPluginStorageApi)));
        Assert.False(typeof(IPluginStorageApi).IsAssignableFrom(typeof(IPluginAppStorageApi)));
    }

    private sealed class StorageConsumer : IPluginAppStorageConsumer, IPluginStorageConsumer
    {
        public IPluginAppStorageApi? Application { get; private set; }

        public IPluginStorageApi? Catalog { get; private set; }

        public void InitializeAppStorage(IPluginAppStorageApi storage) => Application = storage;

        public void InitializeStorage(IPluginStorageApi storage) => Catalog = storage;
    }

    private sealed class InMemoryAppStorage : IPluginAppStorageApi, IPluginStorageApi
    {
        private readonly Dictionary<string, InMemoryCollection> collections = new(StringComparer.Ordinal);

        public IPluginCollection OpenCollection(string name) =>
            collections.TryGetValue(name, out var existing)
                ? existing
                : collections[name] = new InMemoryCollection(name);
    }

    private sealed class InMemoryCollection : IPluginCollection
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
    }
}
