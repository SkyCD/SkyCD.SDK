using System;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.PluginData;

/// <summary>A plugin-owned collection whose working storage is removed when disposed.</summary>
/// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
/// <typeparam name="TId">The record identifier type.</typeparam>
public interface IPluginTemporaryCollection<TRecord, TId> : IPluginCollection<TRecord, TId>, IDisposable
    where TRecord : class, IModel<TId>
    where TId : notnull;
