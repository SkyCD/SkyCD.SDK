using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Collections;
using SkyCD.SDK.Capabilities.Storage;
using SkyCD.SDK.Models;
using System.Linq.Expressions;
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
        Assert.Same(persisted, capability.Settings.FindById("plugin"));
        capability.Settings.Clear();
        Assert.Equal("Default greeting", capability.Settings.Single().Greeting);
    }

    [Fact]
    public void ModelsAndCollectionsShareTheCommonContracts()
    {
        var capability = new SettingsCapability(new InMemorySettingsStorage());

        Assert.IsAssignableFrom<IModel>(new CatalogItem("entry", "Entry", CatalogItemKind.File));
        Assert.IsAssignableFrom<IModel>(new PluginSettings());
        Assert.IsAssignableFrom<IModel>(new TrustedHost());
        Assert.IsAssignableFrom<ICatalogQueryableCollection<PluginSettings>>(capability.Settings);
        Assert.IsAssignableFrom<ICatalogQueryableCollection<TrustedHost>>(capability.TrustedHosts);
        Assert.True(typeof(ICatalogQueryableCollection<ICatalog>).IsAssignableFrom(typeof(ICatalogCollection)));
        Assert.True(typeof(ICatalogQueryableCollection<CatalogItem>).IsAssignableFrom(typeof(ICatalogItemsCollection)));
        var queried = Assert.Single(capability.Settings.ToList());
        Assert.Equal("Default greeting", queried.Greeting);
    }

    [Fact]
    public void TableCollectionRoundTripsRecordsThroughTheContract()
    {
        var capability = new SettingsCapability(new InMemorySettingsStorage());
        var hosts = capability.TrustedHosts;

        hosts["example.com:22"] = new TrustedHost { Id = "example.com:22", Fingerprint = "SHA256:abc" };

        var record = hosts.FindById("example.com:22");

        Assert.NotNull(record);
        Assert.Equal("example.com:22", record!.Id);
        Assert.Equal("SHA256:abc", record.Fingerprint);
        Assert.Single(hosts.Where(host => host.Fingerprint == "SHA256:abc").ToList());
        Assert.Equal(1, hosts.Count());
        Assert.True(hosts.Remove(record));
        Assert.Null(hosts.FindById("example.com:22"));
        Assert.Empty(hosts);
    }

    [Fact]
    public void TemporaryTablesAreIndependentCollections()
    {
        var storage = new InMemorySettingsStorage();
        using var first = storage.CreateTemporaryTable<TrustedHost>("hosts");
        using var second = storage.CreateTemporaryTable<TrustedHost>("hosts");
        first.Add(new TrustedHost { Id = "example.com:22" });

        Assert.Single(first);
        Assert.Empty(second);
        Assert.Throws<ArgumentException>(() => first["different"] = new TrustedHost { Id = "example.com:22" });
        first.Dispose();
        Assert.Empty(first);
    }

    private sealed class SettingsCapability(IPluginDatabaseService storage) : IPluginCapability
    {
        public IPluginSettingsCollection<PluginSettings> Settings { get; } = storage.OpenMainTable<PluginSettings>();

        public IPluginTableCollection<TrustedHost> TrustedHosts { get; } = storage.OpenTable<TrustedHost>("trusted-hosts");
    }

    private sealed class InMemorySettingsStorage : IPluginDatabaseService
    {
        private readonly Dictionary<string, object> tables = new(StringComparer.Ordinal);
        private object? settings;

        public IPluginSettingsCollection<TSettings> OpenMainTable<TSettings>()
            where TSettings : class, IModel, new() =>
            new InMemorySettingsCollection<TSettings>(() => settings as TSettings ?? new TSettings(),
                value => settings = value);

        public IPluginTableCollection<TRecord> OpenTable<TRecord>(string name)
            where TRecord : class, IPluginRecord =>
            GetTable<TRecord>(name);

        public IPluginTemporaryTableCollection<TRecord> CreateTemporaryTable<TRecord>(string name)
            where TRecord : class, IPluginRecord =>
            new InMemoryTable<TRecord>(name);

        private InMemoryTable<TRecord> GetTable<TRecord>(string name)
            where TRecord : class, IPluginRecord =>
            tables.TryGetValue(name, out var existing)
                ? (InMemoryTable<TRecord>)existing
                : (InMemoryTable<TRecord>)(tables[name] = new InMemoryTable<TRecord>(name));
    }

    private sealed class InMemorySettingsCollection<TSettings>(Func<TSettings> get, Action<TSettings> save)
        : IPluginSettingsCollection<TSettings>
        where TSettings : class, IModel, new()
    {
        private IQueryable<TSettings> Query => new[] { Get() }.AsQueryable();
        public Type ElementType => Query.ElementType;
        public Expression Expression => Query.Expression;
        public IQueryProvider Provider => Query.Provider;
        public bool IsReadOnly => false;

        public TSettings Get() => get();
        public void Save(TSettings settings) => save(settings);
        public TSettings? FindById(string id) => id == "plugin" ? Get() : null;
        public void Add(TSettings item) => Save(item);
        public void Clear() => Save(new TSettings());
        public bool Contains(TSettings item) => EqualityComparer<TSettings>.Default.Equals(Get(), item);
        public bool Remove(TSettings item)
        {
            if (!Contains(item)) return false;
            Clear();
            return true;
        }
        public IEnumerator<TSettings> GetEnumerator() => Query.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class InMemoryTable<TRecord>(string name) : IPluginTemporaryTableCollection<TRecord>
        where TRecord : class, IPluginRecord
    {
        private readonly Dictionary<string, TRecord> records = new(StringComparer.Ordinal);
        private IQueryable<TRecord> Query => records.Values.AsQueryable();
        public Type ElementType => Query.ElementType;
        public Expression Expression => Query.Expression;
        public IQueryProvider Provider => Query.Provider;
        public bool IsReadOnly => false;
        public string Name { get; } = name;

        public TRecord? this[string id]
        {
            get => FindById(id);
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                if (id != value.Id) throw new ArgumentException("The record ID must match the key.", nameof(value));
                Add(value);
            }
        }

        public TRecord? FindById(string id) => records.GetValueOrDefault(id);
        public void Add(TRecord item) => records[item.Id] = item;
        public void Clear() => records.Clear();
        public bool Contains(TRecord item) => records.ContainsKey(item.Id);
        public bool Remove(TRecord item) => records.Remove(item.Id);
        public IEnumerator<TRecord> GetEnumerator() => Query.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public void Dispose() => Clear();
    }
}
