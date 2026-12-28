using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// The base of the RFC 7946 geometry DTOs. <see cref="GeoJsonFeatureDto.Geometry"/> holds one of the concrete geometries
    /// (<see cref="GeoJsonPointGeometryDto"/>, <see cref="GeoJsonLineStringGeometryDto"/>, <see cref="GeoJsonMultiLineStringGeometryDto"/>,
    /// <see cref="GeoJsonPolygonGeometryDto"/>, <see cref="GeoJsonMultiPolygonGeometryDto"/>); it is read as the DTO of its
    /// <c>type</c> member and written with that member, so switch on the runtime type to handle each geometry.
    /// </summary>
    public abstract class GeoJsonGeometryDto
    {
    }

    /// <summary>An RFC 7946 <c>Point</c> geometry.</summary>
    public sealed class GeoJsonPointGeometryDto : GeoJsonGeometryDto
    {
        /// <summary>The geometry type; always <c>Point</c>.</summary>
        [JsonPropertyName("type"), JsonInclude, JsonRequired, GeoJsonConst("Point")]
        public string Type { get => "Point"; private set => GeoJsonConstants.Check("type", "Point", value); }

        /// <summary>The position of the point, as <c>[longitude, latitude]</c> in degrees.</summary>
        [JsonPropertyName("coordinates"), JsonRequired]
        public GeoJsonPosition Coordinates { get; init; }
    }

    /// <summary>An RFC 7946 <c>LineString</c> geometry.</summary>
    public sealed class GeoJsonLineStringGeometryDto : GeoJsonGeometryDto
    {
        /// <summary>The geometry type; always <c>LineString</c>.</summary>
        [JsonPropertyName("type"), JsonInclude, JsonRequired, GeoJsonConst("LineString")]
        public string Type { get => "LineString"; private set => GeoJsonConstants.Check("type", "LineString", value); }

        /// <summary>The positions of the line in order, each <c>[longitude, latitude]</c> in degrees.</summary>
        [JsonPropertyName("coordinates"), JsonRequired]
        public IReadOnlyList<GeoJsonPosition> Coordinates { get => _coordinates; init => _coordinates = GeoJsonLists.Freeze(value, "coordinates"); }
        private IReadOnlyList<GeoJsonPosition> _coordinates = GeoJsonLists.Empty<GeoJsonPosition>();
    }

    /// <summary>An RFC 7946 <c>MultiLineString</c> geometry.</summary>
    public sealed class GeoJsonMultiLineStringGeometryDto : GeoJsonGeometryDto
    {
        /// <summary>The geometry type; always <c>MultiLineString</c>.</summary>
        [JsonPropertyName("type"), JsonInclude, JsonRequired, GeoJsonConst("MultiLineString")]
        public string Type { get => "MultiLineString"; private set => GeoJsonConstants.Check("type", "MultiLineString", value); }

        /// <summary>The parts of the geometry; each part is a line, a list of positions in order.</summary>
        [JsonPropertyName("coordinates"), JsonRequired]
        public IReadOnlyList<IReadOnlyList<GeoJsonPosition>> Coordinates { get => _coordinates; init => _coordinates = GeoJsonLists.Freeze2(value, "coordinates"); }
        private IReadOnlyList<IReadOnlyList<GeoJsonPosition>> _coordinates = GeoJsonLists.Empty<IReadOnlyList<GeoJsonPosition>>();
    }

    /// <summary>An RFC 7946 <c>Polygon</c> geometry: the exterior ring first, then the holes.</summary>
    public sealed class GeoJsonPolygonGeometryDto : GeoJsonGeometryDto
    {
        /// <summary>The geometry type; always <c>Polygon</c>.</summary>
        [JsonPropertyName("type"), JsonInclude, JsonRequired, GeoJsonConst("Polygon")]
        public string Type { get => "Polygon"; private set => GeoJsonConstants.Check("type", "Polygon", value); }

        /// <summary>The rings of the polygon: the exterior ring first, then the holes. Each ring is closed (its last position repeats the first).</summary>
        [JsonPropertyName("coordinates"), JsonRequired]
        public IReadOnlyList<IReadOnlyList<GeoJsonPosition>> Coordinates { get => _coordinates; init => _coordinates = GeoJsonLists.Freeze2(value, "coordinates"); }
        private IReadOnlyList<IReadOnlyList<GeoJsonPosition>> _coordinates = GeoJsonLists.Empty<IReadOnlyList<GeoJsonPosition>>();
    }

    /// <summary>An RFC 7946 <c>MultiPolygon</c> geometry.</summary>
    public sealed class GeoJsonMultiPolygonGeometryDto : GeoJsonGeometryDto
    {
        /// <summary>The geometry type; always <c>MultiPolygon</c>.</summary>
        [JsonPropertyName("type"), JsonInclude, JsonRequired, GeoJsonConst("MultiPolygon")]
        public string Type { get => "MultiPolygon"; private set => GeoJsonConstants.Check("type", "MultiPolygon", value); }

        /// <summary>The polygons of the geometry; each polygon is a list of rings, the exterior ring first, then the holes.</summary>
        [JsonPropertyName("coordinates"), JsonRequired]
        public IReadOnlyList<IReadOnlyList<IReadOnlyList<GeoJsonPosition>>> Coordinates { get => _coordinates; init => _coordinates = GeoJsonLists.Freeze3(value, "coordinates"); }
        private IReadOnlyList<IReadOnlyList<IReadOnlyList<GeoJsonPosition>>> _coordinates = GeoJsonLists.Empty<IReadOnlyList<IReadOnlyList<GeoJsonPosition>>>();
    }
}
