using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Writes a <see cref="GeoJsonGeometryDto"/> as the geometry it is at run time. It is attached to the property that
    /// holds the geometry, so the geometries themselves are written with the default rules, and each one keeps its <c>type</c>.
    /// </summary>
    public sealed class GeoJsonGeometryConverter : JsonConverter<GeoJsonGeometryDto>
    {
        /// <inheritdoc />
        /// <remarks>The geometry is read as the DTO of its <c>type</c> member (RFC 7946 §3.1).</remarks>
        public override GeoJsonGeometryDto Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            JsonElement root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("type", out JsonElement type) || type.ValueKind != JsonValueKind.String)
            {
                throw new JsonException("A GeoJSON geometry is an object with a string 'type' member.");
            }

            Type target = TypeOf(type.GetString() ?? string.Empty);
            return (GeoJsonGeometryDto)JsonSerializer.Deserialize(root.GetRawText(), target, options)!;
        }

        private static Type TypeOf(string type)
        {
            switch (type)
            {
                case "Point": return typeof(PointGeometry);
                case "LineString": return typeof(LineStringGeometry);
                case "MultiLineString": return typeof(MultiLineStringGeometry);
                case "Polygon": return typeof(PolygonGeometry);
                case "MultiPolygon": return typeof(MultiPolygonGeometry);
                default:
                    throw new JsonException("The GeoJSON geometry type '" + type + "' is not one the library produces (Point, LineString, MultiLineString, Polygon, MultiPolygon).");
            }
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, GeoJsonGeometryDto value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }
}
