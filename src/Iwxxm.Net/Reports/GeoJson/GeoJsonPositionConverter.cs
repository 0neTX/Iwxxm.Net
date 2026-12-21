using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Writes a <see cref="GeoJsonPosition"/> as <c>[longitude, latitude]</c>. A non-finite element is an error: RFC 8259 has
    /// no text for it and a position without its coordinate is not a position (decision D13: only property numbers become null).
    /// </summary>
    internal sealed class GeoJsonPositionConverter : JsonConverter<GeoJsonPosition>
    {
        /// <inheritdoc />
        public override GeoJsonPosition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartArray)
            {
                throw new JsonException("A GeoJSON position is a JSON array.");
            }

            reader.Read();
            double lon = ReadNumber(ref reader);
            reader.Read();
            double lat = ReadNumber(ref reader);
            reader.Read();
            if (reader.TokenType != JsonTokenType.EndArray)
            {
                throw new JsonException("A GeoJSON position has exactly two elements.");
            }

            return new GeoJsonPosition(lon, lat);
        }

        private static double ReadNumber(ref Utf8JsonReader reader)
        {
            if (reader.TokenType != JsonTokenType.Number)
            {
                throw new JsonException("A GeoJSON position holds numbers only.");
            }

            return reader.GetDouble();
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, GeoJsonPosition value, JsonSerializerOptions options)
        {
            CheckFinite(value.Lon);
            CheckFinite(value.Lat);
            writer.WriteStartArray();
            GeoJsonNumberText.Write(writer, value.Lon);
            GeoJsonNumberText.Write(writer, value.Lat);
            writer.WriteEndArray();
        }

        private static void CheckFinite(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                throw new InvalidOperationException("RFC 8259 cannot represent the non-finite number " + value.ToString(CultureInfo.InvariantCulture) + " in a GeoJSON position.");
            }
        }
    }
}
