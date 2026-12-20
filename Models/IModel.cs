namespace SkyCD.SDK.Models;

/// <summary>Base contract for a model persisted or queried through a collection.</summary>
/// <typeparam name="TId">The model's identifier type.</typeparam>
public interface IModel<out TId> where TId : notnull
{
    /// <summary>Gets the stable identifier of the model within its collection.</summary>
    TId Id { get; }
}
