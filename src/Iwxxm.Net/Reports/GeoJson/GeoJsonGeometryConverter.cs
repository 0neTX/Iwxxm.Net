using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Writes a <see cref="GeoJsonGeometryDto"/> as the geometry it is at run time. It is attached to the property that
    /// holds the geometry, so the geometries themselves are written with the default rules, and each one keeps its <c>type</c>.
    /// The converter only writes: the DTOs are not read back.
    /// </summary>
    public sealed class GeoJsonGeometryConverter : JsonConverter<GeoJsonGeometryDto>
    {
        /// <inheritdoc />
        public override GeoJsonGeometryDto Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotSupportedException("A GeoJSON geometry DTO is written, not read.");
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, GeoJsonGeometryDto value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }
}
