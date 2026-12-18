using System;
using System.Text.Json;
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
        public string Type { get; init; } = "FeatureCollection";

        /// <summary>The bounding box <c>[minLon, minLat, maxLon, maxLat]</c>, when requested and known.</summary>
        [JsonPropertyName("bbox"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double[]? BoundingBox { get; init; }

        [JsonPropertyName("metadata"), JsonRequired]
        public MetadataProperties Metadata { get; init; } = new MetadataProperties();

        [JsonPropertyName("features"), JsonRequired]
        public GeoJsonFeatureDto[] Features { get; init; } = System.Array.Empty<GeoJsonFeatureDto>();
    }

    /// <summary>
    /// An RFC 7946 <c>Feature</c>. <see cref="Geometry"/> is one of the geometry DTOs, or <c>null</c>. <see cref="Properties"/>
    /// is the properties DTO of the feature's <c>featureType</c>.
    /// </summary>
    public sealed class GeoJsonFeatureDto
    {
        [JsonPropertyName("type"), JsonRequired, GeoJsonConst("Feature")]
        public string Type { get; init; } = "Feature";

        [JsonPropertyName("id"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Id { get; init; }

        [JsonPropertyName("geometry"), JsonRequired, JsonConverter(typeof(GeoJsonGeometryConverter))]
        public GeoJsonGeometryDto? Geometry { get; init; }

        [JsonPropertyName("properties"), JsonRequired]
        public object Properties { get; init; } = new object();

        /// <summary>
        /// Returns the properties as the DTO of their featureType, for example <c>MetarObservationProperties</c> for
        /// <c>METAR_OBSERVATION</c>. A feature that was read from JSON holds them as a <see cref="JsonElement"/>.
        /// </summary>
        /// <typeparam name="T">The properties DTO of the featureType of this feature.</typeparam>
        /// <exception cref="JsonException">The properties do not match the DTO <typeparamref name="T"/>.</exception>
        public T GetProperties<T>() where T : class, IGeoJsonProperties
        {
            if (Properties is T typed)
            {
                return typed;
            }

            string text = Properties is JsonElement element ? element.GetRawText() : JsonSerializer.Serialize(Properties);
            return JsonSerializer.Deserialize<T>(text) ?? throw new JsonException("The properties are null.");
        }
    }
}
