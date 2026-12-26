using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Reads and writes a list of <c>double</c> (<c>bbox</c>, <c>center</c>) with the rule of <see cref="NonFiniteAsNullDoubleConverter"/>
    /// for every element: a non-finite number is written as <c>null</c> and <c>null</c> is read back as <see cref="double.NaN"/>.
    /// It is attached to the members, so a plain <c>JsonSerializer.Deserialize</c> needs no options.
    /// </summary>
    internal sealed class GeoJsonDoubleListConverter : JsonConverter<IReadOnlyList<double>>
    {
        /// <inheritdoc />
        public override IReadOnlyList<double>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartArray)
            {
                throw new JsonException("A list of numbers is a JSON array.");
            }

            var values = new List<double>();
            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            {
                switch (reader.TokenType)
                {
                    case JsonTokenType.Null:
                        values.Add(double.NaN);
                        break;
                    case JsonTokenType.Number:
                        values.Add(reader.GetDouble());
                        break;
                    default:
                        throw new JsonException("A list of numbers holds numbers (or null) only.");
                }
            }

            return values;
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, IReadOnlyList<double> value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            foreach (double number in value)
            {
                if (double.IsNaN(number) || double.IsInfinity(number))
                {
                    writer.WriteNullValue();
                }
                else
                {
                    GeoJsonNumberText.Write(writer, number);
                }
            }

            writer.WriteEndArray();
        }
    }
}
