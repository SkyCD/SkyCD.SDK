using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Plugins;
using SkyCD.SDK.Database.Collections;
using SkyCD.SDK.Database.PluginData;
using Xunit;

namespace SkyCD.SDK.Tests.Database;

public sealed class SettingsStorageContractTests
{
    private sealed class TrustedHost : IModel<string>
    {
        public string Id { get; init; } = string.Empty;
        public string Fingerprint { get; set; } = string.Empty;
    }

    private sealed class NumericRecord : IModel<int>
    {
        public int Id { get; init; }
        public string Value { get; init; } = string.Empty;
    }

    private sealed class PluginSettings : IModel<string>
    {
        public string Id => "settings";
        public string Greeting { get; set; } = "Default greeting";
        public bool Enabled { get; set; }
    }

    [Fact]
    public void SettingsCollectionRoundTripsPluginSettings()
    {
        var capability = new SettingsCapability(new InMemorySettingsStorage());
        var settings = capability.Settings.Get();

        Assert.Equal("Default greeting", settings.Greeting);
        Assert.False(settings.Enabled);

        capability.Settings.Save(new PluginSettings { Greeting = "Hello", Enabled = true });

        var persisted = capability.Settings.Get();
        Assert.Equal("Hello", persisted.Greeting);
        Assert.True(persisted.Enabled);
        Assert.Equal(persisted.Greeting, capability.Settings.FindById("settings")?.Greeting);
        capability.Settings.Clear();
        Assert.Equal("Default greeting", capability.Settings.Single().Greeting);
    }

    [Fact]
    public void ChangedPublishesCommittedSnapshotsAcrossHandles()
    {
        var storage = new InMemorySettingsStorage();
        var subscriber = storage.GetSettingsCollection<PluginSettings, string>();
        var editor = storage.GetSettingsCollection<PluginSettings, string>();
        var notifications = new List<PluginSettings>();
        EventHandler<PluginSettings> onChanged = (_, current) =>
        {
            Assert.Equal(current.Greeting, subscriber.Get().Greeting);
            notifications.Add(current);
        };
        subscriber.Changed += onChanged;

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

        subscriber.Changed -= onChanged;
        editor.Save(new PluginSettings { Greeting = "Again" });
        Assert.Equal(2, notifications.Count);
    }

    [Fact]
    public void ModelsAndCollectionsShareTheCommonContracts()
    {
        var capability = new SettingsCapability(new InMemorySettingsStorage());

        Assert.Equal("entry", Assert.IsAssignableFrom<IModel<string>>(new CatalogItem("entry", "Entry", CatalogItemKind.File)).Id);
        Assert.Equal("settings", Assert.IsAssignableFrom<IModel<string>>(new PluginSettings()).Id);
        Assert.Equal("host", Assert.IsAssignableFrom<IModel<string>>(new TrustedHost { Id = "host" }).Id);
        Assert.False(typeof(IModel<object>).IsAssignableFrom(typeof(IModel<string>)));
        Assert.IsAssignableFrom<IQueryableCollection<PluginSettings, string>>(capability.Settings);
        Assert.IsAssignableFrom<IQueryableCollection<TrustedHost, string>>(capability.TrustedHosts);
        Assert.True(typeof(IQueryableCollection<ICatalog, string>).IsAssignableFrom(typeof(ICatalogCollection)));
        Assert.True(typeof(IQueryableCollection<CatalogItem, string>).IsAssignableFrom(typeof(ICatalogItemsCollection)));
        var queried = Assert.Single(capability.Settings.ToList());
        Assert.Equal("Default greeting", queried.Greeting);
    }

    [Fact]
    public void NamedCollectionRoundTripsRecordsThroughTheContract()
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
    public void PluginCollectionReportsChangedRecordsThroughCommonCollection()
    {
        var storage = new InMemorySettingsStorage();
        IQueryableCollection<TrustedHost, string> hosts = storage.GetCollection<TrustedHost, string>("hosts");
        var changes = new List<string>();
        hosts.Changed += (_, record) => changes.Add(record.Fingerprint);
        var first = new TrustedHost { Id = "host", Fingerprint = "one" };
        var second = new TrustedHost { Id = "host", Fingerprint = "two" };

        hosts.Add(first);
        hosts.Add(second);
        hosts.Add(second);
        Assert.True(hosts.Remove(second));
        Assert.False(hosts.Remove(second));

        Assert.Equal(["one", "two", "two"], changes);
    }

    [Fact]
    public async Task NamedCollectionUsesTheModelIdentifierType()
    {
        var storage = new InMemorySettingsStorage();
        var records = storage.GetCollection<NumericRecord, int>("numeric");
        var changes = new List<int>();
        records.Changed += (_, model) => changes.Add(model.Id);
        var record = new NumericRecord { Id = 42, Value = "value" };

        records[42] = record;
        Assert.Same(record, await records.FindByIdAsync(42));
        Assert.Same(record, records[42]);
        Assert.Null(records.FindById(43));
        Assert.Throws<ArgumentException>(() => records[43] = record);
        Assert.True(records.Remove(record));
        Assert.Equal([42, 42], changes);
    }

    [Fact]
    public void TemporaryCollectionsAreIndependent()
    {
        var storage = new InMemorySettingsStorage();
        using var first = storage.CreateTemporaryCollection<TrustedHost, string>("hosts");
        using var second = storage.CreateTemporaryCollection<TrustedHost, string>("hosts");
        first.Add(new TrustedHost { Id = "example.com:22" });

        Assert.Single(first);
        Assert.Empty(second);
        Assert.Throws<ArgumentException>(() => first["different"] = new TrustedHost { Id = "example.com:22" });
        first.Dispose();
        Assert.Empty(first);
    }

    [Fact]
    public async Task OlderHostsKeepSingleRecordWritesWhenTransactionsAreUnavailable()
    {
        IPluginDatabaseService storage = new InMemorySettingsStorage();

        await Assert.ThrowsAsync<NotSupportedException>(async () => await storage.InTransactionAsync<int>(
            _ => throw new InvalidOperationException("The callback must not run.")));

        var table = storage.GetCollection<NumericRecord, int>("regular");
        await Assert.ThrowsAsync<NotSupportedException>(async () => await table.InTransactionAsync<int>(
            _ => throw new InvalidOperationException("The callback must not run.")));
        var settings = storage.GetSettingsCollection<PluginSettings, string>();
        await Assert.ThrowsAsync<NotSupportedException>(async () => await settings.InTransactionAsync<int>(
            _ => throw new InvalidOperationException("The callback must not run.")));
        table.Add(new NumericRecord { Id = 42, Value = "value" });
        Assert.NotNull(table.FindById(42));
    }

    private sealed class SettingsCapability(IPluginDatabaseService storage) : IPluginCapability
    {
        public IPluginSettingsCollection<PluginSettings, string> Settings { get; } = storage.GetSettingsCollection<PluginSettings, string>();

        public IPluginCollection<TrustedHost, string> TrustedHosts { get; } = storage.GetCollection<TrustedHost, string>("trusted-hosts");
    }

    private sealed class InMemorySettingsStorage : IPluginDatabaseService
    {
        private readonly Dictionary<string, object> collections = new(StringComparer.Ordinal);
        private object? settings;

        public IPluginSettingsCollection<TSettings, TId> GetSettingsCollection<TSettings, TId>()
            where TSettings : class, IModel<TId>, new()
            where TId : notnull =>
            (IPluginSettingsCollection<TSettings, TId>)(settings ??= new InMemorySettingsCollection<TSettings, TId>());

        public IPluginCollection<TRecord, TId> GetCollection<TRecord, TId>(string name)
            where TRecord : class, IModel<TId>
            where TId : notnull =>
            GetOrCreateCollection<TRecord, TId>(name);

        public ITemporaryCollection<TRecord, TId> CreateTemporaryCollection<TRecord, TId>(string name)
            where TRecord : class, IModel<TId>
            where TId : notnull =>
            new InMemoryCollection<TRecord, TId>(name);

        private InMemoryCollection<TRecord, TId> GetOrCreateCollection<TRecord, TId>(string name)
            where TRecord : class, IModel<TId>
            where TId : notnull =>
            collections.TryGetValue(name, out var existing)
                ? (InMemoryCollection<TRecord, TId>)existing
                : (InMemoryCollection<TRecord, TId>)(collections[name] = new InMemoryCollection<TRecord, TId>(name));
    }

    private sealed class InMemorySettingsCollection<TSettings, TId> : IPluginSettingsCollection<TSettings, TId>
        where TSettings : class, IModel<TId>, new()
        where TId : notnull
    {
        private string persisted = JsonSerializer.Serialize(new TSettings());
        public event EventHandler<TSettings>? Changed;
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
            Changed?.Invoke(this, Get());
        }
        public TSettings? FindById(TId id)
        {
            var record = Get();
            return EqualityComparer<TId>.Default.Equals(record.Id, id) ? record : null;
        }
        public void Add(TSettings item) => Save(item);
        public void Clear() => Save(new TSettings());
        public bool Contains(TSettings item) => FindById(item.Id) is not null;
        public bool Remove(TSettings item)
        {
            if (!Contains(item)) return false;
            Clear();
            return true;
        }
        public IEnumerator<TSettings> GetEnumerator() => Query.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class InMemoryCollection<TRecord, TId>(string name) : ITemporaryCollection<TRecord, TId>
        where TRecord : class, IModel<TId>
        where TId : notnull
    {
        private readonly Dictionary<TId, TRecord> records = new();
        private IQueryable<TRecord> Query => records.Values.AsQueryable();
        public Type ElementType => Query.ElementType;
        public Expression Expression => Query.Expression;
        public IQueryProvider Provider => Query.Provider;
        public bool IsReadOnly => false;
        public string Name { get; } = name;
        public event EventHandler<TRecord>? Changed;

        public TRecord? this[TId id]
        {
            get => FindById(id);
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                if (!EqualityComparer<TId>.Default.Equals(id, value.Id)) throw new ArgumentException("The record ID must match the key.", nameof(value));
                Add(value);
            }
        }

        public TRecord? FindById(TId id) => records.GetValueOrDefault(id);
        public void Add(TRecord item)
        {
            if (records.TryGetValue(item.Id, out var current) &&
                JsonSerializer.Serialize(current) == JsonSerializer.Serialize(item)) return;
            records[item.Id] = item;
            Changed?.Invoke(this, item);
        }
        public void Clear()
        {
            var removed = records.Values.ToArray();
            records.Clear();
            foreach (var record in removed) Changed?.Invoke(this, record);
        }
        public bool Contains(TRecord item) => records.ContainsKey(item.Id);
        public bool Remove(TRecord item)
        {
            if (!records.Remove(item.Id, out var removed)) return false;
            Changed?.Invoke(this, removed);
            return true;
        }
        public IEnumerator<TRecord> GetEnumerator() => Query.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public void Dispose() => Clear();
    }
}
