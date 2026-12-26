using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Writes a <see cref="GeoJsonGeometryDto"/> as the geometry it is at run time. It is attached to the property that
    /// holds the geometry, so the geometries themselves are written with the default rules, and each one keeps its <c>type</c>.
    /// </summary>
    internal sealed class GeoJsonGeometryConverter : JsonConverter<GeoJsonGeometryDto>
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
            try
            {
                return (GeoJsonGeometryDto)JsonSerializer.Deserialize(root.GetRawText(), target, options)!;
            }
            catch (JsonException error)
            {
                throw new JsonException("The members of the GeoJSON geometry of type '" + type.GetString() + "' are not those of that type: " + error.Message, error);
            }
        }

        private static Type TypeOf(string type)
        {
            switch (type)
            {
                case "Point": return typeof(GeoJsonPointGeometryDto);
                case "LineString": return typeof(GeoJsonLineStringGeometryDto);
                case "MultiLineString": return typeof(GeoJsonMultiLineStringGeometryDto);
                case "Polygon": return typeof(GeoJsonPolygonGeometryDto);
                case "MultiPolygon": return typeof(GeoJsonMultiPolygonGeometryDto);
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
