using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Iwxxm.Net.Infrastructure.GeoJson.Serialization;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The reading path of the GeoJSON DTOs: a document the library exports can be read back with them.</summary>
    public sealed class GeoJsonReadTests
    {
        [Fact]
        public void Read_EachGeometry_ReturnsItsConcreteType()
        {
            var geometries = new GeoJsonGeometryDto[]
            {
                new GeoJsonPointGeometryDto { Coordinates = new GeoJsonPosition(1, 2) },
                new GeoJsonLineStringGeometryDto { Coordinates = new[] { new GeoJsonPosition(0, 0), new GeoJsonPosition(1, 1) } },
                new GeoJsonMultiLineStringGeometryDto { Coordinates = new[] { new[] { new GeoJsonPosition(0, 0), new GeoJsonPosition(1, 1) } } },
                new GeoJsonPolygonGeometryDto { Coordinates = new[] { new[] { new GeoJsonPosition(0, 0), new GeoJsonPosition(1, 0), new GeoJsonPosition(1, 1), new GeoJsonPosition(0, 0) } } },
                new GeoJsonMultiPolygonGeometryDto { Coordinates = new[] { new[] { new[] { new GeoJsonPosition(0, 0), new GeoJsonPosition(1, 0), new GeoJsonPosition(1, 1), new GeoJsonPosition(0, 0) } } } },
            };

            foreach (GeoJsonGeometryDto geometry in geometries)
            {
                string written = JsonSerializer.Serialize(new GeoJsonFeatureDto { Geometry = geometry });
                GeoJsonFeatureDto read = JsonSerializer.Deserialize<GeoJsonFeatureDto>(written)!;

                Assert.Equal(geometry.GetType(), read.Geometry!.GetType());
                Assert.Equal(written, JsonSerializer.Serialize(read));
            }
        }

        [Fact]
        public void Read_UnknownGeometryType_IsAJsonException()
        {
            string json = "{\"type\":\"Feature\",\"geometry\":{\"type\":\"GeometryCollection\",\"geometries\":[]},\"properties\":{}}";

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GeoJsonFeatureDto>(json));
        }

        [Fact]
        public void Read_EveryGeneratedFeatureOfTheGoldenFiles_ReadsWithoutError()
        {
            int features = 0;
            foreach (string file in GoldenGeoJsonFiles())
            {
                using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file));
                foreach (JsonElement feature in document.RootElement.GetProperty("features").EnumerateArray())
                {
                    GeoJsonFeatureDto read = JsonSerializer.Deserialize<GeoJsonFeatureDto>(feature.GetRawText())!;
                    // RFC 7946 allows a null geometry (a report without an area); every other feature keeps its geometry.
                    if (feature.GetProperty("geometry").ValueKind == JsonValueKind.Null)
                    {
                        Assert.Null(read.Geometry);
                    }
                    else
                    {
                        Assert.NotNull(read.Geometry);
                    }

                    features++;
                }
            }

            Assert.True(features > 0, "The golden files hold no feature to read.");
        }

        [Fact]
        public void Read_PropertiesOfAFeature_CanBeReadWithTheDtoOfItsFeatureType()
        {
            string json = File.ReadAllText(GoldenGeoJsonFiles().First(f => f.EndsWith("metar-A3-1.compact.geojson", StringComparison.Ordinal)));
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement feature = document.RootElement.GetProperty("features")[0];

            GeoJsonFeatureDto read = JsonSerializer.Deserialize<GeoJsonFeatureDto>(feature.GetRawText())!;
            var properties = Assert.IsType<MetarObservationProperties>(read.Properties);

            Assert.Equal("YUDO", properties.AerodromeDesignator);
        }

        [Fact]
        public void Schemas_Names_CannotBeMutatedThroughACast()
        {
            IReadOnlyList<string> names = GeoJsonSchemas.Names;
            Assert.False(names is string[]);
            Assert.False(names is IList<string> list && !list.IsReadOnly);

            string first = names[0];
            if (names is IList<string> asList)
            {
                Assert.Throws<NotSupportedException>(() => asList[0] = "changed");
            }

            Assert.Equal(first, GeoJsonSchemas.Names[0]);
        }

        [Fact]
        public void Schemas_ListEveryFeatureTypeAndMetadata()
        {
            Assert.Contains("METAR_OBSERVATION", GeoJsonSchemas.Names);
            Assert.Contains("metadata", GeoJsonSchemas.Names);
        }

        [Fact]
        public void Schemas_GetSchema_ReturnsAJsonSchemaDocument()
        {
            using JsonDocument schema = JsonDocument.Parse(GeoJsonSchemas.GetSchema("METAR_OBSERVATION"));

            Assert.Equal("https://json-schema.org/draft/2020-12/schema", schema.RootElement.GetProperty("$schema").GetString());
        }

        [Fact]
        public void Schemas_GetSchemaOfAnUnknownName_IsAnArgumentException()
        {
            Assert.Throws<ArgumentException>(() => GeoJsonSchemas.GetSchema("NOT_A_FEATURE_TYPE"));
        }

        [Fact]
        public void Read_PropertiesOfEveryGoldenFeature_RoundTripWithTheDtoOfTheirFeatureType()
        {
            // The DTO of each featureType reads the properties and writes them back byte for byte.
            int checkedFeatures = 0;
            // The compact files hold the properties exactly as the serializer writes them (the pretty ones are indented).
            foreach (string file in GoldenGeoJsonFiles().Where(f => f.EndsWith(".compact.geojson", StringComparison.Ordinal)))
            {
                using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file));
                foreach (JsonElement feature in document.RootElement.GetProperty("features").EnumerateArray())
                {
                    string raw = feature.GetProperty("properties").GetRawText();
                    string featureType = feature.GetProperty("properties").GetProperty("featureType").GetString()!;
                    Type dto = GeoJsonPropertyTypes.For(featureType);

                    object? properties = JsonSerializer.Deserialize(raw, dto);

                    Assert.NotNull(properties);
                    Assert.Equal(raw, GeoJsonSerializer.Serialize(properties!, indented: false));
                    checkedFeatures++;
                }
            }

            Assert.True(checkedFeatures > 0, "The golden files hold no feature to check.");
        }

        [Fact]
        public void GetProperties_ReturnsTheDtoOfTheFeatureType()
        {
            string json = File.ReadAllText(GoldenGeoJsonFiles().First(f => f.EndsWith("metar-A3-1.compact.geojson", StringComparison.Ordinal)));
            using JsonDocument document = JsonDocument.Parse(json);
            GeoJsonFeatureDto feature = JsonSerializer.Deserialize<GeoJsonFeatureDto>(document.RootElement.GetProperty("features")[0].GetRawText())!;

            MetarObservationProperties metar = feature.GetProperties<MetarObservationProperties>();

            Assert.Equal("YUDO", metar.AerodromeDesignator);
            Assert.Equal(new DateTimeOffset(2012, 8, 22, 16, 30, 0, TimeSpan.Zero), metar.ObservationTimeUtc);
        }

        [Fact]
        public void Read_InstantWithoutAnOffset_IsAJsonException()
        {
            // System.Text.Json would read this instant in the local time zone of the machine; the DTO refuses it.
            string json = "{\"featureType\":\"METAR_OBSERVATION\",\"reportId\":\"x\",\"reportType\":\"Metar\",\"issueTimeUtc\":\"2025-01-01T00:00:00\","
                + "\"aerodromeDesignator\":\"YUDO\",\"observationTimeUtc\":\"2025-01-01T00:00:00+00:00\",\"isAutomatedStation\":false,\"isNilObservation\":false,\"cloudAndVisibilityOk\":false}";

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<MetarObservationProperties>(json));
        }

        private static IEnumerable<string> GoldenGeoJsonFiles()
        {
            string golden = Path.Combine(RepositoryRoot(), "tests", "Iwxxm.Net.Tests", "Golden");
            return Directory.GetFiles(golden, "*.geojson", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal);
        }

        private static string RepositoryRoot()
        {
            string? directory = AppContext.BaseDirectory;
            while (directory != null && !File.Exists(Path.Combine(directory, "Iwxxm.Net.slnx")))
            {
                directory = Path.GetDirectoryName(directory);
            }

            return directory ?? throw new InvalidOperationException("The repository root (Iwxxm.Net.slnx) was not found.");
        }
    }
}
