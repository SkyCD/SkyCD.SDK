using System;
using SkyCD.SDK.Capabilities.Storage;

namespace SkyCD.SDK.Collections;

/// <summary>A plugin-owned collection whose working table is removed when disposed.</summary>
/// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
public interface IPluginTemporaryTableCollection<TRecord> : IPluginTableCollection<TRecord>, IDisposable
    where TRecord : class, IPluginRecord;
