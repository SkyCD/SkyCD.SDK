using System;

namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>A plugin-owned collection whose contents are removed when the handle is disposed.</summary>
public interface IPluginTemporaryCollection : IPluginCollection, IDisposable;
