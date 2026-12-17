using System;
using System.Text.Json;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>
    /// CONTRIBUTING.md, "GeoJSON Conformance Rule": a position is a JSON array <c>[longitude, latitude]</c> (RFC 7946 §3.1.1)
    /// for every serializer, including a plain <see cref="JsonSerializer"/> with default options.
    /// </summary>
    public sealed class GeoJsonPositionContractTests
    {
        [Fact]
        public void Position_WithDefaultOptions_IsAnArrayOfLongitudeAndLatitude()
        {
            string json = JsonSerializer.Serialize(new GeoJsonPosition(1.5, -2.25));

            Assert.Equal("[1.5,-2.25]", json);
        }

        [Fact]
        public void Geometry_WithDefaultOptions_WritesEveryPositionAsAnArray()
        {
            var line = new LineStringGeometry
            {
                Coordinates = new[] { new GeoJsonPosition(0, 0), new GeoJsonPosition(10, 5) },
            };

            string json = JsonSerializer.Serialize(line);

            Assert.Equal("{\"type\":\"LineString\",\"coordinates\":[[0,0],[10,5]]}", json);
        }

        [Fact]
        public void Position_WithDefaultOptions_RoundTripsFromAnArray()
        {
            GeoJsonPosition position = JsonSerializer.Deserialize<GeoJsonPosition>("[12.5,-3]");

            Assert.Equal(12.5, position.Lon);
            Assert.Equal(-3, position.Lat);
        }

        [Fact]
        public void Position_WithDefaultOptions_NonFiniteIsAnError()
        {
            Assert.Throws<InvalidOperationException>(() => JsonSerializer.Serialize(new GeoJsonPosition(double.NaN, 0)));
            Assert.Throws<InvalidOperationException>(() => JsonSerializer.Serialize(new GeoJsonPosition(0, double.PositiveInfinity)));
        }

        [Fact]
        public void Position_WithANonNumericElement_IsAJsonException()
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GeoJsonPosition>("[\"12\",-3]"));
        }
    }
}
