using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The API a consumer uses to read an exported GeoJSON document and to write one to a stream.</summary>
    public sealed class GeoJsonConsumerApiTests
    {
        private const string BulletinPath = "Samples/external/metoffice/example-iwxxm-2025-2-sigwx-non-operational.xml";
        private const string SigwxPath = "Samples/wmo-examples/WAFS-Example.xml";

        private static string ExportedBulletin(bool indented = false) =>
            IwxxmParser.ParseFileToGeoJson(BulletinPath, new GeoJsonExportOptions(indented: indented)).Value;

        [Fact]
        public void Read_FullDocument_KeepsTheSigwxReportsOfTheMetadata()
        {
            MeteorologicalBulletin bulletin = IwxxmParser.ParseBulletinFile(BulletinPath).Value;
            Sigwx[] charts = bulletin.Reports.OfType<Sigwx>().ToArray();
            Assert.NotEmpty(charts);

            GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(ExportedBulletin())!;

            IReadOnlyList<SigwxReportMetadata> summaries = document.Metadata.SigwxReports!;
            Assert.NotNull(summaries);
            Assert.Equal(charts.Length, summaries.Count);
            for (int i = 0; i < charts.Length; i++)
            {
                Assert.Equal(charts[i].Id, summaries[i].Id);
                Assert.Equal(charts[i].LowerLimit.Amount, summaries[i].LowerElevation);
                Assert.Equal(charts[i].UpperLimit.Amount, summaries[i].UpperElevation);
                Assert.Equal(charts[i].ValidFromUtc, summaries[i].ValidFromUtc);
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Read_FullDocument_WritesBackTheSameText(bool indented)
        {
            string json = ExportedBulletin(indented);

            GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json)!;
            string again = JsonSerializer.Serialize(document, GeoJsonSerializerOptions.Create(indented));

            Assert.Equal(json, again);
        }

        [Fact]
        public void GetProperties_OfEveryFeature_IsTheDtoOfItsFeatureType()
        {
            string json = ExportedBulletin();
            GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(json)!;
            using JsonDocument raw = JsonDocument.Parse(json);
            JsonElement[] rawFeatures = raw.RootElement.GetProperty("features").EnumerateArray().ToArray();
            Assert.NotEmpty(document.Features);
            Assert.Equal(rawFeatures.Length, document.Features.Count);

            for (int i = 0; i < rawFeatures.Length; i++)
            {
                string featureType = rawFeatures[i].GetProperty("properties").GetProperty("featureType").GetString()!;

                IGeoJsonProperties properties = document.Features[i].GetProperties();

                Assert.Same(properties, document.Features[i].Properties);
                Assert.Equal(GeoJsonPropertyTypes.For(featureType), properties.GetType());
            }
        }

        [Fact]
        public void GetProperties_OfAFeatureWithAnUnknownFeatureType_IsAJsonException_WhileThePropertiesAreKept()
        {
            GeoJsonFeatureDto feature = JsonSerializer.Deserialize<GeoJsonFeatureDto>(
                "{\"type\":\"Feature\",\"geometry\":null,\"properties\":{\"featureType\":\"NOT_A_FEATURE_TYPE\"}}")!;

            JsonException error = Assert.Throws<JsonException>(() => feature.GetProperties());

            Assert.Contains("NOT_A_FEATURE_TYPE", error.Message);
            Assert.Equal("NOT_A_FEATURE_TYPE", Assert.IsType<UnknownGeoJsonProperties>(feature.Properties).FeatureType);
            Assert.Equal(GeoJsonFeatureType.Unknown, feature.GetFeatureType());
            Assert.Throws<JsonException>(() => feature.GetProperties<MetarObservationProperties>());
        }

        [Fact]
        public void GetProperties_OfAFeatureWithoutFeatureType_IsAJsonException()
        {
            GeoJsonFeatureDto feature = JsonSerializer.Deserialize<GeoJsonFeatureDto>("{\"type\":\"Feature\",\"geometry\":null,\"properties\":{}}")!;

            Assert.Throws<JsonException>(() => feature.GetProperties());
            Assert.Throws<JsonException>(() => new GeoJsonFeatureDto().GetProperties());
            Assert.Null(Assert.IsType<UnknownGeoJsonProperties>(feature.Properties).FeatureType);
            Assert.Equal(GeoJsonFeatureType.Unknown, new GeoJsonFeatureDto().GetFeatureType());
        }

        [Fact]
        public void GetPropertiesOfT_WithAnotherFeatureType_IsAJsonException_MetarVersusSpeci()
        {
            GeoJsonFeatureDto metar = FirstFeatureOf("metar-A3-1");
            GeoJsonFeatureDto speci = FirstFeatureOf("speci-A3-2");

            Assert.IsType<MetarObservationProperties>(metar.GetProperties<MetarObservationProperties>());
            Assert.IsType<SpeciObservationProperties>(speci.GetProperties<SpeciObservationProperties>());

            JsonException error = Assert.Throws<JsonException>(() => speci.GetProperties<MetarObservationProperties>());
            Assert.Contains("SPECI_OBSERVATION", error.Message);
            Assert.Contains("METAR_OBSERVATION", error.Message);
            Assert.Throws<JsonException>(() => metar.GetProperties<SpeciObservationProperties>());
        }

        [Fact]
        public void GetPropertiesOfT_WithAMetadataDto_IsAnInvalidOperationException()
        {
            GeoJsonFeatureDto metar = FirstFeatureOf("metar-A3-1");

            Assert.Throws<InvalidOperationException>(() => metar.GetProperties<MetadataProperties>());
        }

        [Fact]
        public void GetPropertiesOfT_OfAFeatureBuiltInCode_ChecksTheFeatureTypeToo()
        {
            var feature = new GeoJsonFeatureDto { Properties = new SpeciObservationProperties() };

            Assert.Throws<JsonException>(() => feature.GetProperties<MetarObservationProperties>());
            Assert.NotNull(feature.GetProperties<SpeciObservationProperties>());
        }

        [Fact]
        public void SerializerOptions_ReadAndWriteTheDocumentWithUserSettings()
        {
            JsonSerializerOptions options = GeoJsonSerializerOptions.Create();
            options.PropertyNameCaseInsensitive = true;

            GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(ExportedBulletin(), options)!;

            Assert.NotEmpty(document.Features);
            Assert.Single(options.Converters, c => c.GetType().Name == "NonFiniteAsNullDoubleConverter");
        }

        [Fact]
        public void SerializerOptions_Configure_AddsTheRuleOnceAndKeepsTheUserSettings()
        {
            var own = new JsonSerializerOptions { WriteIndented = true };

            GeoJsonSerializerOptions.Configure(GeoJsonSerializerOptions.Configure(own));

            Assert.True(own.WriteIndented);
            Assert.Single(own.Converters, c => c.GetType().Name == "NonFiniteAsNullDoubleConverter");
            Assert.Throws<ArgumentNullException>(() => GeoJsonSerializerOptions.Configure(null!));
        }

        [Fact]
        public void Export_ToTextWriterAndStream_WriteTheTextOfTheStringExport()
        {
            IwxxmDocument document = IwxxmParser.ParseFile(SigwxPath).Value;
            string expected = IwxxmGeoJsonExporter.ToGeoJson(document).Value;

            using (var writer = new StringWriter())
            {
                Result<long> written = IwxxmGeoJsonExporter.Default.ExportTo(document, writer);

                Assert.True(written.IsSuccess);
                Assert.Equal(expected, writer.ToString());
                Assert.Equal(expected.Length, written.Value);
            }

            using (var stream = new MemoryStream())
            {
                Result<long> written = IwxxmGeoJsonExporter.Default.ExportTo(document, stream);

                Assert.True(written.IsSuccess);
                byte[] bytes = stream.ToArray();
                Assert.Equal(bytes.Length, written.Value);
                Assert.Equal(expected, new UTF8Encoding(false).GetString(bytes));
                Assert.NotEqual(0xEF, bytes[0]);
            }
        }

        [Fact]
        public async Task ExportAsync_ToTextWriterAndStream_WriteTheTextOfTheStringExport()
        {
            IwxxmDocument document = IwxxmParser.ParseFile(SigwxPath).Value;
            string expected = IwxxmGeoJsonExporter.ToGeoJson(document, GeoJsonExportOptions.Pretty).Value;

            using (var writer = new StringWriter())
            {
                Result<long> written = await IwxxmGeoJsonExporter.Default.ExportToAsync(document, writer, GeoJsonExportOptions.Pretty);

                Assert.True(written.IsSuccess);
                Assert.Equal(expected, writer.ToString());
            }

            using (var stream = new MemoryStream())
            {
                Result<long> written = await IwxxmGeoJsonExporter.Default.ExportToAsync(document, stream, GeoJsonExportOptions.Pretty);

                Assert.True(written.IsSuccess);
                Assert.Equal(expected, Encoding.UTF8.GetString(stream.ToArray()));
            }
        }

        [Fact]
        public void Export_ToANullDestinationOrDocument_IsAnArgumentNullException()
        {
            IwxxmDocument document = IwxxmParser.ParseFile(SigwxPath).Value;

            Assert.Throws<ArgumentNullException>(() => IwxxmGeoJsonExporter.Default.ExportTo(document, (Stream)null!));
            Assert.Throws<ArgumentNullException>(() => IwxxmGeoJsonExporter.Default.ExportTo(document, (TextWriter)null!));
            Assert.Throws<ArgumentNullException>(() => IwxxmGeoJsonExporter.Default.ExportTo(null!, new StringWriter()));
        }

        [Fact]
        public void FeatureTypeTable_ListsEveryDtoThatDeclaresAFeatureType()
        {
            var declared = typeof(IwxxmParser).Assembly.GetTypes()
                .Select(t => (Type: t, Schema: t.GetCustomAttributes(typeof(GeoJsonSchemaAttribute), false).Cast<GeoJsonSchemaAttribute>().SingleOrDefault()?.Name))
                .Where(x => x.Schema != null && x.Schema != "metadata")
                .ToDictionary(x => x.Schema!, x => x.Type);

            Assert.Equal(declared.OrderBy(p => p.Key, StringComparer.Ordinal), GeoJsonPropertyTypes.All.OrderBy(p => p.Key, StringComparer.Ordinal));
            foreach (var pair in declared)
            {
                Assert.Equal(pair.Key, GeoJsonPropertyTypes.FeatureTypeOf(pair.Value));
            }

            Assert.Null(GeoJsonPropertyTypes.FeatureTypeOf(typeof(MetadataProperties)));
        }

        [Fact]
        public void PublicApi_DoesNotExposeTheSchemaAttributesNorTheConverters()
        {
            string[] exported = typeof(IwxxmParser).Assembly.GetExportedTypes().Select(t => t.Name).ToArray();

            foreach (string hidden in new[]
            {
                "GeoJsonSchemaAttribute", "GeoJsonConstAttribute", "GeoJsonGeometryConverter", "GeoJsonInstantConverter", "GeoJsonPositionConverter",
            })
            {
                Assert.DoesNotContain(hidden, exported);
            }

            Assert.Contains("GeoJsonSchemas", exported);
            Assert.Contains("GeoJsonSerializerOptions", exported);
        }

        private static GeoJsonFeatureDto FirstFeatureOf(string golden)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Golden", "suite", golden + ".compact.geojson");
            GeoJsonFeatureCollectionDto document = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(File.ReadAllText(path))!;
            return document.Features[0];
        }
    }
}
