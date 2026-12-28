using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Writes a non-finite <c>double</c> property as <c>null</c> (decision D13). A finite value is written as a JSON number;
    /// <c>null</c> is read back as <see cref="double.NaN"/> (the sign of an infinity is not kept).
    /// Positions do not use this converter: <see cref="GeoJsonPositionConverter"/> rejects non-finite coordinates.
    /// </summary>
    internal sealed class NonFiniteAsNullDoubleConverter : JsonConverter<double>
    {
        /// <summary>A <c>null</c> token must reach <see cref="Read"/>: it is how a non-finite value was written.</summary>
        public override bool HandleNull => true;

        /// <summary>Reads a number; a <c>null</c> token (a non-finite value as written) is read back as <see cref="double.NaN"/>.</summary>
        public override double Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => reader.TokenType == JsonTokenType.Null ? double.NaN : reader.GetDouble();

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                writer.WriteNullValue();
                return;
            }

            GeoJsonNumberText.Write(writer, value);
        }
    }
}
