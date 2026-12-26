using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Marks the DTOs that hold the <c>properties</c> of a GeoJSON feature (one per <c>featureType</c>, for example
    /// <see cref="MetarObservationProperties"/>) and the root <c>metadata</c> object (<see cref="MetadataProperties"/>).
    /// <see cref="GeoJsonFeatureDto.GetProperties()"/> returns it. <see cref="SigwxReportMetadata"/> and
    /// <see cref="MetadataProperties"/> also implement it, but they are not the properties of a feature: they are not a valid
    /// <c>T</c> for <c>GetProperties&lt;T&gt;()</c>, which throws <see cref="System.InvalidOperationException"/> for them.
    /// <para>
    /// Serializing or deserializing a value typed as this interface goes through the converter of the contract: a write
    /// gives the members of the DTO it is at run time, a read gives the DTO of the <c>featureType</c> of the object (an
    /// <see cref="UnknownGeoJsonProperties"/> when the library does not declare it).
    /// </para>
    /// </summary>
    [JsonConverter(typeof(GeoJsonPropertiesConverter))]
    public interface IGeoJsonProperties
    {
    }
}
