using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The number text of 1.x, which .NET Framework needs because its <c>System.Text.Json</c> writes 17 digits.</summary>
    public sealed class GeoJsonNumberTextTests
    {
        [Theory]
        [InlineData(61.8, "61.8")]
        [InlineData(0.1, "0.1")]
        [InlineData(-12.34, "-12.34")]
        [InlineData(0.30000000000000004, "0.30000000000000004")]
        [InlineData(1e21, "1E+21")]
        [InlineData(1e-7, "1E-07")]
        [InlineData(double.MaxValue, "1.7976931348623157E+308")]
        [InlineData(double.MinValue, "-1.7976931348623157E+308")]
        [InlineData(0.0, "0")]
        [InlineData(42.0, "42")]
        [InlineData(-180.0, "-180")]
        public void Shortest_IsTheInvariantTextOfDotNet_AndParsesBack(double value, string expected)
        {
            CultureInfo previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("de-DE");

                string text = GeoJsonNumberText.Shortest(value);

                Assert.Equal(expected, text);
                Assert.Equal(value, double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture));
#if !NETFRAMEWORK
                Assert.Equal(JsonSerializer.Serialize(value), text);
#endif
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

#if !NETFRAMEWORK
        [Fact]
        public void Write_OnDotNet_UsesTheNativeNumberWriter()
        {
            // Guards the runtime probe: the fallback path is for .NET Framework only.
            Assert.True(GeoJsonNumberText.NativeTextIsShortest);
        }
#endif

        [Fact]
        public void Shortest_NegativeZero_IsTheTextOf1x()
        {
            // 1.x wrote what ToString gives: "-0" on .NET, "0" on .NET Framework.
            double negativeZero = BitConverter.Int64BitsToDouble(long.MinValue);

            Assert.Equal(negativeZero.ToString("G15", CultureInfo.InvariantCulture), GeoJsonNumberText.Shortest(negativeZero));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void WriteShortest_KeepsTheLayoutOfTheWriter(bool indented)
        {
            Assert.Equal(
                Document(indented, (writer, value) => writer.WriteNumberValue(value)),
                Document(indented, GeoJsonNumberText.WriteShortest));
        }

        private static string Document(bool indented, Action<Utf8JsonWriter, double> number)
        {
            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = indented }))
            {
                writer.WriteStartObject();
                writer.WritePropertyName("a");
                number(writer, 1.5);
                writer.WritePropertyName("b");
                writer.WriteStartArray();
                number(writer, 2);
                number(writer, -3.25);
                writer.WriteEndArray();
                writer.WriteEndObject();
            }

            return Encoding.UTF8.GetString(stream.ToArray());
        }
    }
}
