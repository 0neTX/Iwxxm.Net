namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Marks the DTOs that hold the <c>properties</c> of a GeoJSON feature (one per <c>featureType</c>, for example
    /// <see cref="MetarObservationProperties"/>) and the root <c>metadata</c> object (<see cref="MetadataProperties"/>).
    /// <see cref="GeoJsonFeatureDto.GetProperties()"/> returns it. <see cref="SigwxReportMetadata"/> and
    /// <see cref="MetadataProperties"/> also implement it, but they are not the properties of a feature: they are not a valid
    /// <c>T</c> for <c>GetProperties&lt;T&gt;()</c>, which throws <see cref="System.InvalidOperationException"/> for them.
    /// </summary>
    public interface IGeoJsonProperties
    {
    }
}
