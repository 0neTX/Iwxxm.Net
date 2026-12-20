namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Marks the DTOs that hold the <c>properties</c> of a GeoJSON feature (one per <c>featureType</c>, for example
    /// <see cref="MetarObservationProperties"/>) and the root <c>metadata</c> object (<see cref="MetadataProperties"/>).
    /// <see cref="GeoJsonFeatureDto.GetProperties()"/> returns it.
    /// </summary>
    public interface IGeoJsonProperties
    {
    }
}
