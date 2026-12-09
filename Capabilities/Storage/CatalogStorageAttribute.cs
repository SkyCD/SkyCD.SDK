using System;

namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>
/// Requests catalog-scoped <see cref="IPluginDataStorage"/> on a capability constructor parameter.
/// Resolve collections when needed so they follow the open catalog.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class CatalogStorageAttribute : Attribute;
