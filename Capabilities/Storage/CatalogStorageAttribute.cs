using System;
using SkyCD.SDK.Services;

namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>
/// Requests catalog-scoped <see cref="IPluginDocumentService"/> on a capability constructor parameter.
/// Resolve collections when needed so they follow the open catalog.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class CatalogStorageAttribute : Attribute;
