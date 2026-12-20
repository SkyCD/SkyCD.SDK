using System;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Collections;

/// <summary>A plugin-owned collection whose working table is removed when disposed.</summary>
/// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
/// <typeparam name="TId">The record identifier type.</typeparam>
public interface IPluginTemporaryTableCollection<TRecord, TId> : IPluginTableCollection<TRecord, TId>, IDisposable
    where TRecord : class, IModel<TId>
    where TId : notnull;
