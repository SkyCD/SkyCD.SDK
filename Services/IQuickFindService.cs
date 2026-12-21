namespace SkyCD.SDK.Services;

/// <summary>Provides the current Quick Find search from the host's catalog browser.</summary>
public interface IQuickFindService
{
    /// <summary>Gets the current search, or null when Quick Find has no active query.</summary>
    QuickFindState? ActiveSearch { get; }
}
