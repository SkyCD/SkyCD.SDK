using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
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
        Assert.Equal(persisted.Greeting, capability.Settings.FindById("plugin")?.Greeting);
        capability.Settings.Clear();
        Assert.Equal("Default greeting", capability.Settings.Single().Greeting);
    }

    [Fact]
    public void SettingsChangedPublishesCommittedSnapshotsAcrossHandles()
    {
        var storage = new InMemorySettingsStorage();
        var subscriber = storage.OpenMainTable<PluginSettings>();
        var editor = storage.OpenMainTable<PluginSettings>();
        var notifications = new List<PluginSettings>();
        EventHandler<PluginSettings> onChanged = (_, current) =>
        {
            Assert.Equal(current.Greeting, subscriber.Get().Greeting);
            notifications.Add(current);
        };
        subscriber.SettingsChanged += onChanged;

        var edited = editor.Get();
        edited.Greeting = "Hello";
        Assert.Empty(notifications);
        Assert.Equal("Default greeting", subscriber.Get().Greeting);

        editor.Save(edited);
        Assert.Equal("Hello", Assert.Single(notifications).Greeting);
        editor.Save(new PluginSettings { Greeting = "Hello" });
        Assert.Single(notifications);

        editor.Clear();
        Assert.Equal("Default greeting", notifications[1].Greeting);
        Assert.Equal("Hello", notifications[0].Greeting);
        Assert.Equal(2, notifications.Count);

        subscriber.SettingsChanged -= onChanged;
        editor.Save(new PluginSettings { Greeting = "Again" });
        Assert.Equal(2, notifications.Count);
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
            (IPluginSettingsCollection<TSettings>)(settings ??= new InMemorySettingsCollection<TSettings>());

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

    private sealed class InMemorySettingsCollection<TSettings> : IPluginSettingsCollection<TSettings>
        where TSettings : class, IModel, new()
    {
        private string persisted = JsonSerializer.Serialize(new TSettings());
        public event EventHandler<TSettings>? SettingsChanged;
        private IQueryable<TSettings> Query => new[] { Get() }.AsQueryable();
        public Type ElementType => Query.ElementType;
        public Expression Expression => Query.Expression;
        public IQueryProvider Provider => Query.Provider;
        public bool IsReadOnly => false;

        public TSettings Get() => JsonSerializer.Deserialize<TSettings>(persisted)!;
        public void Save(TSettings settings)
        {
            var serialized = JsonSerializer.Serialize(settings);
            if (serialized == persisted) return;
            persisted = serialized;
            SettingsChanged?.Invoke(this, Get());
        }
        public TSettings? FindById(string id) => id == "plugin" ? Get() : null;
        public void Add(TSettings item) => Save(item);
        public void Clear() => Save(new TSettings());
        public bool Contains(TSettings item) => JsonSerializer.Serialize(item) == persisted;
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
