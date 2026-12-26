using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Marks the DTOs that hold the <c>properties</c> of a GeoJSON feature (one per <c>featureType</c>, for example
    /// <see cref="MetarObservationProperties"/>) and the root <c>metadata</c> object (<see cref="MetadataProperties"/>).
    /// <see cref="GeoJsonFeatureDto.GetProperties()"/> returns it. <see cref="UnknownGeoJsonProperties"/>,
    /// <see cref="MetadataProperties"/> and <see cref="SigwxReportMetadata"/> also implement it, but they are not the typed
    /// properties of a known feature type: <c>GetProperties()</c> throws a <see cref="System.Text.Json.JsonException"/> for an
    /// <see cref="UnknownGeoJsonProperties"/>, and <c>GetProperties&lt;T&gt;()</c> throws
    /// <see cref="System.InvalidOperationException"/> for those three types. To reach the properties of an unknown feature
    /// type, read <c>feature.Properties</c>.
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
