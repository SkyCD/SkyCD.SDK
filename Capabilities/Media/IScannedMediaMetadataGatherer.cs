namespace SkyCD.SDK.Capabilities.Media;

/// <summary>
/// Gathers cacheable metadata for a scanned medium and its existing direct file children.
/// The host supplies <see cref="MediaTarget.ScannedChildNames"/> in the media root input.
/// Write root metadata through the gatherer's editable properties and enqueue child metadata
/// as work items named exactly as the corresponding scanned children.
/// </summary>
public interface IScannedMediaMetadataGatherer : IMetadataGatherer
{
}
