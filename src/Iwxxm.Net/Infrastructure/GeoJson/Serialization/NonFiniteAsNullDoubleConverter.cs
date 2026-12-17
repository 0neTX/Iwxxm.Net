using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Infrastructure.GeoJson.Serialization
{
    /// <summary>
    /// Writes a non-finite <c>double</c> property as <c>null</c> (decision D13). A finite value is written as a JSON number.
    /// Positions do not use this converter: <see cref="Iwxxm.Net.Reports.GeoJsonPositionConverter"/> rejects non-finite coordinates.
    /// </summary>
    internal sealed class NonFiniteAsNullDoubleConverter : JsonConverter<double>
    {
        /// <inheritdoc />
        public override double Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.GetDouble();

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteNumberValue(value);
        }
    }
}
