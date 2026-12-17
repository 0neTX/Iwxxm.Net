using System.Text.Json.Serialization;

#pragma warning disable CS1591 // The properties are the GeoJSON members; their meaning is the one of RFC 7946.

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// An RFC 7946 <c>FeatureCollection</c>: the report metadata and the features. Member order is the order of the
    /// declarations.
    /// </summary>
    public sealed class GeoJsonFeatureCollectionDto
    {
        [JsonPropertyName("type"), JsonRequired, GeoJsonConst("FeatureCollection")]
        public string Type { get; set; } = "FeatureCollection";

        /// <summary>The bounding box <c>[minLon, minLat, maxLon, maxLat]</c>, when requested and known.</summary>
        [JsonPropertyName("bbox"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double[]? BoundingBox { get; set; }

        [JsonPropertyName("metadata"), JsonRequired]
        public MetadataProperties Metadata { get; set; } = new MetadataProperties();

        [JsonPropertyName("features"), JsonRequired]
        public GeoJsonFeatureDto[] Features { get; set; } = System.Array.Empty<GeoJsonFeatureDto>();
    }

    /// <summary>
    /// An RFC 7946 <c>Feature</c>. <see cref="Geometry"/> is one of the geometry DTOs, or <c>null</c>. <see cref="Properties"/>
    /// is the properties DTO of the feature's <c>featureType</c>.
    /// </summary>
    public sealed class GeoJsonFeatureDto
    {
        [JsonPropertyName("type"), JsonRequired, GeoJsonConst("Feature")]
        public string Type { get; set; } = "Feature";

        [JsonPropertyName("id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Id { get; set; }

        [JsonPropertyName("geometry"), JsonRequired, JsonConverter(typeof(GeoJsonGeometryConverter))]
        public GeoJsonGeometryDto? Geometry { get; set; }

        [JsonPropertyName("properties"), JsonRequired]
        public object Properties { get; set; } = new object();
    }
}
