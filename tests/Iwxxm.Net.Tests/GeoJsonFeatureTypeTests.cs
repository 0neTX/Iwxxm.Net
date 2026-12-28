using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Iwxxm.Net.Reports;
using Iwxxm.Net.Tests.GeoJsonSchema;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The <see cref="GeoJsonFeatureType"/> enumeration and its relation to the string featureType.</summary>
    public sealed class GeoJsonFeatureTypeTests
    {
        private static IEnumerable<GeoJsonFeatureType> Members() =>
            Enum.GetValues(typeof(GeoJsonFeatureType)).Cast<GeoJsonFeatureType>().Where(m => m != GeoJsonFeatureType.Unknown);

        [Fact]
        public void Members_MapOneToOne_ToTheFeatureTypesOfTheSchemas()
        {
            string[] fromEnum = Members().Select(GeoJsonFeatureTypes.ToName).OrderBy(n => n, StringComparer.Ordinal).ToArray();
            string[] fromSchemas = GeoJsonSchemas.Names.Where(n => n != "metadata").OrderBy(n => n, StringComparer.Ordinal).ToArray();

            Assert.Equal(fromSchemas, fromEnum);
            Assert.Equal(fromEnum.Length, fromEnum.Distinct(StringComparer.Ordinal).Count());
        }

        [Fact]
        public void Unknown_IsZero()
        {
            Assert.Equal(0, (int)GeoJsonFeatureType.Unknown);
        }

        [Fact]
        public void ToName_AndParse_RoundTrip_ForEveryMember()
        {
            foreach (GeoJsonFeatureType member in Members())
            {
                string name = GeoJsonFeatureTypes.ToName(member);
                Assert.Equal(member, GeoJsonFeatureTypes.Parse(name));
                Assert.True(GeoJsonFeatureTypes.TryParse(name, out GeoJsonFeatureType parsed));
                Assert.Equal(member, parsed);
            }
        }

        [Fact]
        public void ToName_Rejects_UnknownAndUndefinedValues()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => GeoJsonFeatureTypes.ToName(GeoJsonFeatureType.Unknown));
            Assert.Throws<ArgumentOutOfRangeException>(() => GeoJsonFeatureTypes.ToName((GeoJsonFeatureType)9999));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("metadata")]
        [InlineData("jetstream")]
        [InlineData("Jetstream")]
        [InlineData(" JETSTREAM")]
        [InlineData("SOME_FUTURE_TYPE")]
        public void Parse_OfAnythingElse_IsUnknown_AndDoesNotThrow(string? text)
        {
            Assert.Equal(GeoJsonFeatureType.Unknown, GeoJsonFeatureTypes.Parse(text));
            Assert.False(GeoJsonFeatureTypes.TryParse(text, out GeoJsonFeatureType parsed));
            Assert.Equal(GeoJsonFeatureType.Unknown, parsed);
        }

        [Fact]
        public void GetFeatureType_OfAReadFeature_WithAnUnknownType_IsUnknown_WhileGetPropertiesThrows_AndPropertiesKeepsTheRawString()
        {
            const string json = "{\"type\":\"Feature\",\"geometry\":null,\"properties\":{\"featureType\":\"SOME_FUTURE_TYPE\"}}";
            GeoJsonFeatureDto feature = JsonSerializer.Deserialize<GeoJsonFeatureDto>(json)!;

            Assert.Equal(GeoJsonFeatureType.Unknown, feature.GetFeatureType());
            Assert.Throws<JsonException>(() => feature.GetProperties());
            Assert.Equal("SOME_FUTURE_TYPE", Assert.IsType<UnknownGeoJsonProperties>(feature.Properties).FeatureType);
        }

        [Theory]
        [InlineData("{\"type\":\"Feature\",\"geometry\":null,\"properties\":{}}")]
        [InlineData("{\"type\":\"Feature\",\"geometry\":null,\"properties\":{\"featureType\":7}}")]
        [InlineData("{\"type\":\"Feature\",\"geometry\":null,\"properties\":{\"featureType\":null}}")]
        [InlineData("{\"type\":\"Feature\",\"geometry\":null,\"properties\":[]}")]
        public void GetFeatureType_OfReadFeatureWithoutAUsableFeatureType_IsUnknown(string json)
        {
            GeoJsonFeatureDto feature = JsonSerializer.Deserialize<GeoJsonFeatureDto>(json)!;

            Assert.Equal(GeoJsonFeatureType.Unknown, feature.GetFeatureType());
        }

        [Fact]
        public void GetFeatureType_OfAKnownReadFeature_IsTheMember()
        {
            // The properties are read as the DTO of their featureType, so the members that DTO requires must be there.
            string json = JsonSerializer.Serialize(new GeoJsonFeatureDto { Properties = new JetstreamCorePointProperties() });
            GeoJsonFeatureDto feature = JsonSerializer.Deserialize<GeoJsonFeatureDto>(json)!;

            Assert.Equal(GeoJsonFeatureType.JetstreamCorePoint, feature.GetFeatureType());
        }

        [Fact]
        public void GetFeatureType_OfAHandBuiltFeature_UsesTheDto_AndIsUnknownForEmptyProperties()
        {
            var typed = new GeoJsonFeatureDto { Properties = new MetarObservationProperties() };
            var speci = new GeoJsonFeatureDto { Properties = new SpeciObservationProperties() };
            var empty = new GeoJsonFeatureDto();
            var metadata = new GeoJsonFeatureDto { Properties = new MetadataProperties() };

            Assert.Equal(GeoJsonFeatureType.MetarObservation, typed.GetFeatureType());
            Assert.Equal(GeoJsonFeatureType.SpeciObservation, speci.GetFeatureType());
            Assert.Equal(GeoJsonFeatureType.Unknown, empty.GetFeatureType());
            Assert.Equal(GeoJsonFeatureType.Unknown, metadata.GetFeatureType());
        }

        [Fact]
        public void GetFeatureType_DoesNotChangeTheSerializedOutput()
        {
            var feature = new GeoJsonFeatureDto { Properties = new JetstreamProperties() };
            string before = JsonSerializer.Serialize(feature);

            _ = feature.GetFeatureType();

            Assert.Equal(before, JsonSerializer.Serialize(feature));
            Assert.DoesNotContain("GetFeatureType", before, StringComparison.Ordinal);
        }

        [Fact]
        public void ConsumerRoundTrip_WithPlainSerializer_ValidatesAgainstTheSchemas_AndReadsBack()
        {
            var issued = new DateTimeOffset(2026, 12, 17, 6, 0, 0, TimeSpan.Zero);
            var collection = new GeoJsonFeatureCollectionDto
            {
                Metadata = new MetadataProperties
                {
                    Id = "report-1",
                    ReportType = "Sigwx",
                    IssueTimeUtc = issued,
                    ReportStatus = "NORMAL",
                    PermissibleUsage = "OPERATIONAL",
                },
                Features = new[]
                {
                    new GeoJsonFeatureDto
                    {
                        Id = "js-1",
                        Geometry = new GeoJsonPointGeometryDto { Coordinates = new GeoJsonPosition(10.5, 45.25) },
                        Properties = new JetstreamProperties
                        {
                            ReportId = "report-1",
                            ReportType = "Sigwx",
                            IssueTimeUtc = issued,
                            CoreLevel = 300,
                            CoreLevelUom = "FL",
                        },
                    },
                },
            };

            string json = JsonSerializer.Serialize(collection);

            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;
            AssertConforms(root.GetProperty("metadata"), "metadata");
            foreach (JsonElement feature in root.GetProperty("features").EnumerateArray())
            {
                JsonElement properties = feature.GetProperty("properties");
                Assert.Equal("JETSTREAM", properties.GetProperty("featureType").GetString());
                AssertConforms(properties, properties.GetProperty("featureType").GetString()!);
            }

            GeoJsonFeatureCollectionDto read = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json)!;
            GeoJsonFeatureDto readFeature = Assert.Single(read.Features);
            Assert.Equal(GeoJsonFeatureType.Jetstream, readFeature.GetFeatureType());
            JetstreamProperties jetstream = readFeature.GetProperties<JetstreamProperties>();
            Assert.Equal(300, jetstream.CoreLevel);
            Assert.Equal(issued, jetstream.IssueTimeUtc);
            Assert.Equal(GeoJsonFeatureType.Jetstream, GeoJsonFeatureTypes.Parse(jetstream.FeatureType));
        }

        private static void AssertConforms(JsonElement value, string schemaName)
        {
            JsonNode schema = JsonNode.Parse(GeoJsonSchemas.GetSchema(schemaName))!;
            IReadOnlyList<string> errors = GeoJsonSchemaValidator.Validate(value, schema);
            Assert.True(errors.Count == 0, schemaName + ": " + string.Join("; ", errors));
        }
    }
}
