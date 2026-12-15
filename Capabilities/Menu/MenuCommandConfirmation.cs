namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>A confirmation the host displays before it starts a menu command.</summary>
public sealed record MenuCommandConfirmation(string Title, string Message);
