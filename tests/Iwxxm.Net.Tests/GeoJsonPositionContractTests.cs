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
            var line = new GeoJsonLineStringGeometryDto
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
        public void Geometry_InAFeature_KeepsItsOwnType()
        {
            // The geometry property is declared as the base type; the converter must still write the runtime type.
            var geometries = new (GeoJsonGeometryDto Geometry, string Type)[]
            {
                (new GeoJsonPointGeometryDto { Coordinates = new GeoJsonPosition(1, 2) }, "Point"),
                (new GeoJsonLineStringGeometryDto { Coordinates = new[] { new GeoJsonPosition(0, 0), new GeoJsonPosition(1, 1) } }, "LineString"),
                (new GeoJsonMultiLineStringGeometryDto { Coordinates = new[] { new[] { new GeoJsonPosition(0, 0), new GeoJsonPosition(1, 1) } } }, "MultiLineString"),
                (new GeoJsonPolygonGeometryDto { Coordinates = new[] { new[] { new GeoJsonPosition(0, 0), new GeoJsonPosition(1, 0), new GeoJsonPosition(1, 1), new GeoJsonPosition(0, 0) } } }, "Polygon"),
                (new GeoJsonMultiPolygonGeometryDto { Coordinates = new[] { new[] { new[] { new GeoJsonPosition(0, 0), new GeoJsonPosition(1, 0), new GeoJsonPosition(1, 1), new GeoJsonPosition(0, 0) } } } }, "MultiPolygon"),
            };

            foreach ((GeoJsonGeometryDto geometry, string type) in geometries)
            {
                string json = JsonSerializer.Serialize(new GeoJsonFeatureDto { Geometry = geometry, Properties = new object() });
                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement written = document.RootElement.GetProperty("geometry");

                Assert.Equal(type, written.GetProperty("type").GetString());
                Assert.Equal(JsonValueKind.Array, written.GetProperty("coordinates").ValueKind);

                // The same geometry serialized on its own keeps the same shape.
                Assert.Equal(JsonSerializer.Serialize(geometry, geometry.GetType()), JsonSerializer.Serialize(written));
            }
        }

        [Fact]
        public void Position_WithANonNumericElement_IsAJsonException()
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GeoJsonPosition>("[\"12\",-3]"));
        }
    }
}
