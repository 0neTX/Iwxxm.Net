using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using Iwxxm.Net.Infrastructure.GeoJson.Serialization;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>GeoJSON serialization robustness (AUD-L9): round-trip numbers, null-safe string lists, JavaScript-safe escaping, valid holes.</summary>
    public sealed class GeoJsonWriterRobustnessTests
    {
        [Theory]
        [InlineData(0.1)]
        [InlineData(0.30000000000000004)]
        [InlineData(123.45678901234567)]
        [InlineData(-179.99999999999997)]
        [InlineData(1e-300)]
        [InlineData(double.MaxValue)]
        [InlineData(double.MinValue)]
        [InlineData(double.Epsilon)]
        public void Numbers_RoundTripExactly(double value)
        {
            string json = GeoJsonSerializer.Serialize(new { v = value }, indented: false);

            using JsonDocument parsed = JsonDocument.Parse(json);
            Assert.Equal(value, parsed.RootElement.GetProperty("v").GetDouble());
        }

        [Fact]
        public void RandomNumbers_RoundTripExactly()
        {
            var random = new Random(42);
            for (int i = 0; i < 20_000; i++)
            {
                double value = (random.NextDouble() - 0.5) * Math.Pow(10, random.Next(-10, 10));
                string json = GeoJsonSerializer.Serialize(new { v = value }, indented: false);
                Assert.Equal(value, double.Parse(json.Substring(5, json.Length - 6), NumberStyles.Float, CultureInfo.InvariantCulture));
            }
        }

        [Fact]
        public void StringListWithNull_WritesJsonNull()
        {
            string json = GeoJsonSerializer.Serialize(new { list = new List<string?> { "a", null, "b" } }, indented: false);

            Assert.Equal("{\"list\":[\"a\",null,\"b\"]}", json);
        }

        [Fact]
        public void LineAndParagraphSeparators_AreEscaped()
        {
            // Built from char codes: the separators must be real characters in the value, not escapes in this source.
            string value = "a" + (char)0x2028 + "b" + (char)0x2029 + "c";

            string json = GeoJsonSerializer.Serialize(new { s = value }, indented: false);

            Assert.Equal("{\"s\":\"a\\u2028b\\u2029c\"}", json);
        }

        [Fact]
        public void DegenerateHole_IsRejected()
        {
            var exterior = new[] { new Wgs84Coordinate(0, 0), new Wgs84Coordinate(0, 10), new Wgs84Coordinate(10, 10), new Wgs84Coordinate(0, 0) };
            var hole = new[] { new Wgs84Coordinate(1, 1), new Wgs84Coordinate(1, 2), new Wgs84Coordinate(1, 1) };

            Result<GeoPolygon> result = GeoPolygon.Create(exterior, new[] { hole });

            Assert.Equal("GEO-POLYGON-HOLE-DEGENERATE", Assert.Single(result.Errors).Code);
        }
    }
}
