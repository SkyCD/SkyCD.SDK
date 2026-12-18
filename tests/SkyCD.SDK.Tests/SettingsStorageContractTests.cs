using System;
using System.Collections.Generic;
using System.Linq;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Storage;
using SkyCD.SDK.Models;
using SkyCD.SDK.Repositories;
using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class SettingsStorageContractTests
{
    private sealed class TrustedHost : IPluginRecord
    {
        public string Id { get; set; } = string.Empty;
        public string Fingerprint { get; set; } = string.Empty;
    }

    private sealed class PluginSettings : IModel
    {
        public string Greeting { get; set; } = "Default greeting";
        public bool Enabled { get; set; }
    }

    [Fact]
    public void MainTableRoundTripsPluginSettings()
    {
        var capability = new SettingsCapability(new InMemorySettingsStorage());
        var settings = capability.Settings.Get();

        Assert.Equal("Default greeting", settings.Greeting);
        Assert.False(settings.Enabled);

        capability.Settings.Save(new PluginSettings { Greeting = "Hello", Enabled = true });

        var persisted = capability.Settings.Get();
        Assert.Equal("Hello", persisted.Greeting);
        Assert.True(persisted.Enabled);
    }

    [Fact]
    public void ModelsAndRepositoriesShareTheCommonContracts()
    {
        var capability = new SettingsCapability(new InMemorySettingsStorage());

        Assert.IsAssignableFrom<IModel>(new CatalogRecord("entry", "Entry", CatalogRecordKind.File));
        Assert.IsAssignableFrom<IModel>(new PluginSettings());
        Assert.IsAssignableFrom<IModel>(new TrustedHost());
        Assert.IsAssignableFrom<IRepository<PluginSettings>>(capability.Settings);
        Assert.IsAssignableFrom<IRepository<TrustedHost>>(capability.TrustedHosts);
        Assert.True(typeof(IRepository<CatalogRecord>).IsAssignableFrom(typeof(ICatalogReadRepository)));
        var queried = Assert.Single(((IRepository<PluginSettings>)capability.Settings).Query().ToList());
        Assert.Equal("Default greeting", queried.Greeting);
    }

    [Fact]
    public void TableRepositoryRoundTripsRecordsThroughTheContract()
    {
        var capability = new SettingsCapability(new InMemorySettingsStorage());
        var hosts = capability.TrustedHosts;

        hosts.Upsert(new TrustedHost { Id = "example.com:22", Fingerprint = "SHA256:abc" });

        var record = hosts.Get("example.com:22");

        Assert.NotNull(record);
        Assert.Equal("example.com:22", record!.Id);
        Assert.Equal("SHA256:abc", record.Fingerprint);
        Assert.Single(hosts.Query().Where(host => host.Fingerprint == "SHA256:abc").ToList());
        Assert.Equal(1, hosts.Query().Count());
        Assert.True(hosts.Delete("example.com:22"));
        Assert.Null(hosts.Get("example.com:22"));
        Assert.Empty(hosts.GetAll());
    }

    private sealed class SettingsCapability(IPluginDatabaseService storage) : IPluginCapability
    {
        public IPluginSettingsRepository<PluginSettings> Settings { get; } = storage.OpenMainTable<PluginSettings>();

        public IPluginTableRepository<TrustedHost> TrustedHosts { get; } = storage.OpenTable<TrustedHost>("trusted-hosts");
    }

    private sealed class InMemorySettingsStorage : IPluginDatabaseService
    {
        private readonly Dictionary<string, object> tables = new(StringComparer.Ordinal);
        private object? settings;

        public IPluginSettingsRepository<TSettings> OpenMainTable<TSettings>()
            where TSettings : class, IModel, new() =>
            new InMemorySettingsRepository<TSettings>(() => settings as TSettings ?? new TSettings(),
                value => settings = value);

        public IPluginTableRepository<TRecord> OpenTable<TRecord>(string name)
            where TRecord : class, IPluginRecord =>
            GetTable<TRecord>(name);

        public IPluginTemporaryTableRepository<TRecord> CreateTemporaryTable<TRecord>(string name)
            where TRecord : class, IPluginRecord =>
            new InMemoryTable<TRecord>(name);

        private InMemoryTable<TRecord> GetTable<TRecord>(string name)
            where TRecord : class, IPluginRecord =>
            tables.TryGetValue(name, out var existing)
                ? (InMemoryTable<TRecord>)existing
                : (InMemoryTable<TRecord>)(tables[name] = new InMemoryTable<TRecord>(name));
    }

    private sealed class InMemorySettingsRepository<TSettings>(Func<TSettings> get, Action<TSettings> save)
        : IPluginSettingsRepository<TSettings>
        where TSettings : class, IModel, new()
    {
        public TSettings Get() => get();

        public void Save(TSettings settings) => save(settings);
    }

    private sealed class InMemoryTable<TRecord>(string name) : IPluginTemporaryTableRepository<TRecord>
        where TRecord : class, IPluginRecord
    {
        private readonly Dictionary<string, TRecord> records = new(StringComparer.Ordinal);

        public string Name { get; } = name;

        public IQueryable<TRecord> Query() => records.Values.ToList().AsQueryable();

        public TRecord? Get(string id) => records.GetValueOrDefault(id);

        public IReadOnlyList<TRecord> GetAll() => records.Values.ToList();

        public void Upsert(TRecord record) => records[record.Id] = record;

        public bool Delete(string id) => records.Remove(id);

        public void Dispose() => records.Clear();
    }
}
