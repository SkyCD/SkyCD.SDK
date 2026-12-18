using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>A typed record stored in a plugin-owned table.</summary>
/// <remarks>
/// Declare public properties using CLR naming conventions. The host persists their names as camel-case JSON
/// and isolates the table by the owning plugin identity.
/// </remarks>
public interface IPluginRecord : IModel
{
    /// <summary>Gets or sets the stable record identifier within the table.</summary>
    string Id { get; set; }
}
