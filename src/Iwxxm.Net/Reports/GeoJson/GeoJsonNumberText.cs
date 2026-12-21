using System.Globalization;
using System.Text.Json;

namespace Iwxxm.Net.Reports
{
    /// <summary>
    /// Writes a finite <c>double</c> with its shortest round-trip text on every runtime. On .NET Framework (and Mono)
    /// <c>System.Text.Json</c> writes 17 significant digits (<c>61.799999999999997</c>), where 1.x wrote <c>61.8</c>.
    /// </summary>
    internal static class GeoJsonNumberText
    {
        // A probe of what System.Text.Json does, not of the runtime name. Runtimes that write the shortest text keep
        // their native writer, so their output does not change.
        internal static readonly bool NativeTextIsShortest = JsonSerializer.Serialize(0.1) == "0.1";

        /// <summary>Writes <paramref name="value"/>, which must be finite, as a JSON number.</summary>
        public static void Write(Utf8JsonWriter writer, double value)
        {
            if (NativeTextIsShortest)
            {
                writer.WriteNumberValue(value);
                return;
            }

            WriteShortest(writer, value);
        }

        /// <summary>
        /// Writes the text of <see cref="Shortest"/> unchanged. <see cref="JsonElement.WriteTo"/> keeps the text of a number
        /// and, unlike <c>WriteRawValue</c>, indents it like any other value.
        /// </summary>
        internal static void WriteShortest(Utf8JsonWriter writer, double value)
        {
            using JsonDocument number = JsonDocument.Parse(Shortest(value));
            number.RootElement.WriteTo(writer);
        }

        /// <summary>
        /// The shortest of <c>G15</c>, <c>G16</c> and <c>G17</c> that parses back to <paramref name="value"/>, as the 1.x writer
        /// did (<c>G17</c> always round-trips). Negative zero is <c>-0</c> on .NET and <c>0</c> on .NET Framework.
        /// </summary>
        internal static string Shortest(double value)
        {
            string text = value.ToString("G15", CultureInfo.InvariantCulture);
            if (ParsesBackTo(text, value))
            {
                return text;
            }

            text = value.ToString("G16", CultureInfo.InvariantCulture);
            return ParsesBackTo(text, value) ? text : value.ToString("G17", CultureInfo.InvariantCulture);
        }

        // TryParse and not Parse: near double.MaxValue the G15 text rounds above the maximum, which .NET Framework rejects
        // with an OverflowException.
        private static bool ParsesBackTo(string text, double value) =>
            double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed) && parsed == value;
    }
}
