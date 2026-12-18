using System;

namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>A plugin-owned typed table whose contents are removed when the handle is disposed.</summary>
/// <typeparam name="TRecord">The plugin-defined record model.</typeparam>
public interface IPluginTemporaryTableRepository<TRecord> : IPluginTableRepository<TRecord>, IDisposable
    where TRecord : class, IPluginRecord;
