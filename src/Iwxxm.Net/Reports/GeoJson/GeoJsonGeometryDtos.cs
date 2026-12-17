using System.Text.Json.Serialization;

#pragma warning disable CS1591 // The properties are the GeoJSON members; their meaning is the one of RFC 7946.

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The base of the RFC 7946 geometry DTOs. A property declared as this type is written by
    /// <see cref="GeoJsonGeometryConverter"/> (attached to that property, not to this class: an attribute on the class
    /// would be inherited by the geometries and loop), which writes the runtime type, so each geometry keeps its own <c>type</c>.
    /// </summary>
    public abstract class GeoJsonGeometryDto
    {
    }

    /// <summary>An RFC 7946 <c>Point</c> geometry.</summary>
    public sealed class PointGeometry : GeoJsonGeometryDto
    {
        [JsonPropertyName("type"), JsonRequired, GeoJsonConst("Point")]
        public string Type { get; set; } = "Point";

        [JsonPropertyName("coordinates"), JsonRequired]
        public GeoJsonPosition Coordinates { get; set; }
    }

    /// <summary>An RFC 7946 <c>LineString</c> geometry.</summary>
    public sealed class LineStringGeometry : GeoJsonGeometryDto
    {
        [JsonPropertyName("type"), JsonRequired, GeoJsonConst("LineString")]
        public string Type { get; set; } = "LineString";

        [JsonPropertyName("coordinates"), JsonRequired]
        public GeoJsonPosition[] Coordinates { get; set; } = System.Array.Empty<GeoJsonPosition>();
    }

    /// <summary>An RFC 7946 <c>MultiLineString</c> geometry.</summary>
    public sealed class MultiLineStringGeometry : GeoJsonGeometryDto
    {
        [JsonPropertyName("type"), JsonRequired, GeoJsonConst("MultiLineString")]
        public string Type { get; set; } = "MultiLineString";

        [JsonPropertyName("coordinates"), JsonRequired]
        public GeoJsonPosition[][] Coordinates { get; set; } = System.Array.Empty<GeoJsonPosition[]>();
    }

    /// <summary>An RFC 7946 <c>Polygon</c> geometry: the exterior ring first, then the holes.</summary>
    public sealed class PolygonGeometry : GeoJsonGeometryDto
    {
        [JsonPropertyName("type"), JsonRequired, GeoJsonConst("Polygon")]
        public string Type { get; set; } = "Polygon";

        [JsonPropertyName("coordinates"), JsonRequired]
        public GeoJsonPosition[][] Coordinates { get; set; } = System.Array.Empty<GeoJsonPosition[]>();
    }

    /// <summary>An RFC 7946 <c>MultiPolygon</c> geometry.</summary>
    public sealed class MultiPolygonGeometry : GeoJsonGeometryDto
    {
        [JsonPropertyName("type"), JsonRequired, GeoJsonConst("MultiPolygon")]
        public string Type { get; set; } = "MultiPolygon";

        [JsonPropertyName("coordinates"), JsonRequired]
        public GeoJsonPosition[][][] Coordinates { get; set; } = System.Array.Empty<GeoJsonPosition[][]>();
    }
}
