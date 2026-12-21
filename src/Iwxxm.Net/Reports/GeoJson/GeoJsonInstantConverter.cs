using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Reads and writes an instant of a GeoJSON property. A text without an offset (<c>Z</c> or <c>±hh:mm</c>) is rejected:
    /// <c>System.Text.Json</c> would read it in the local time zone of the machine, so the same document could mean
    /// different instants on different machines. Writing uses the standard <c>System.Text.Json</c> form.
    /// </summary>
    internal sealed class GeoJsonInstantConverter : JsonConverter<DateTimeOffset>
    {
        /// <inheritdoc />
        public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException("A GeoJSON instant is a string.");
            }

            return Parse(reader.GetString() ?? string.Empty);
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }

        /// <summary>Parses an instant that carries its own offset.</summary>
        /// <exception cref="JsonException">The text has no offset or is not an instant.</exception>
        internal static DateTimeOffset Parse(string instant)
        {
            bool hasOffset = instant.EndsWith("Z", StringComparison.Ordinal)
                || (instant.Length >= 6 && (instant[instant.Length - 6] == '+' || instant[instant.Length - 6] == '-') && instant[instant.Length - 3] == ':');
            if (!hasOffset)
            {
                throw new JsonException("The GeoJSON instant '" + instant + "' has no offset; it must end with Z or ±hh:mm.");
            }

            if (!DateTimeOffset.TryParse(instant, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTimeOffset value))
            {
                throw new JsonException("The GeoJSON instant '" + instant + "' is not a date and time.");
            }

            return value;
        }
    }
}
