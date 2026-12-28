using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests
{
    /// <summary>The typed seam of the exporter: <c>ToFeatureCollection</c> and <c>ToMetadata</c> agree with the text of <c>ToGeoJson</c>.</summary>
    public sealed class GeoJsonFeatureCollectionSeamTests
    {
        private const string SamplesDirectory = "Samples/wmo-examples";
        private const string MetarPath = "Samples/wmo-examples/metar-A3-1.xml";
        private const string BulletinPath = "Samples/external/metoffice/example-iwxxm-2025-2-sigwx-non-operational.xml";

        [Fact]
        public void ToFeatureCollection_SerializedWithTheGeoJsonOptions_EqualsToGeoJson_ForEverySample()
        {
            string[] files = Directory.GetFiles(SamplesDirectory, "*.xml").OrderBy(f => f, StringComparer.Ordinal).ToArray();
            Assert.NotEmpty(files);

            int exported = 0;
            foreach (string file in files)
            {
                Result<IwxxmDocument> parsed = IwxxmParser.ParseFile(file);
                if (parsed.IsFailure)
                    continue;

                foreach (GeoJsonExportOptions options in new[]
                {
                    GeoJsonExportOptions.Default,
                    GeoJsonExportOptions.Pretty,
                    new GeoJsonExportOptions(indented: false, includeBoundingBox: false),
                    new GeoJsonExportOptions(indented: true, includeBoundingBox: false),
                })
                {
                    Result<string> text = IwxxmGeoJsonExporter.ToGeoJson(parsed.Value, options);
                    Result<GeoJsonFeatureCollectionDto> typed = IwxxmGeoJsonExporter.ToFeatureCollection(parsed.Value, options);
                    Assert.Equal(text.IsSuccess, typed.IsSuccess);
                    if (text.IsFailure)
                    {
                        Assert.Equal(text.Errors[0].Code, typed.Errors[0].Code);
                        continue;
                    }

                    Assert.Equal(text.Value, JsonSerializer.Serialize(typed.Value, GeoJsonSerializerOptions.Create(options.Indented)));
                    exported++;
                }
            }

            Assert.True(exported > 0);
        }

        [Fact]
        public void ToFeatureCollection_HonoursIncludeBoundingBox()
        {
            IwxxmDocument document = IwxxmParser.ParseFile("Samples/wmo-examples/WAFS-Example.xml").Value;

            Assert.NotNull(IwxxmGeoJsonExporter.ToFeatureCollection(document).Value.BoundingBox);
            Assert.Null(IwxxmGeoJsonExporter.ToFeatureCollection(document, new GeoJsonExportOptions(false, false)).Value.BoundingBox);
            Assert.NotNull(IwxxmGeoJsonExporter.ToFeatureCollection(document, new GeoJsonExportOptions(false, true)).Value.BoundingBox);
        }

        [Fact]
        public void ToFeatureCollection_NullDocument_ThrowsLikeToGeoJson()
        {
            Assert.Equal(
                Assert.Throws<ArgumentNullException>(() => IwxxmGeoJsonExporter.ToGeoJson(null!)).ParamName,
                Assert.Throws<ArgumentNullException>(() => IwxxmGeoJsonExporter.ToFeatureCollection(null!)).ParamName);
            Assert.Throws<ArgumentNullException>(() => IwxxmGeoJsonExporter.ToMetadata(null!));
        }

        [Fact]
        public void ToFeatureCollection_ExportFailure_IsAFailedResultWithTheSameCode()
        {
            IwxxmDocument document = IwxxmParser.ParseFile(MetarPath).Value;
            IwxxmGeoJsonExporter failing = new IwxxmParserBuilder().UseGeoJsonExporter(new ThrowingBuild()).BuildGeoJsonExporter();

            Result<string> text = failing.Export(document);
            Result<GeoJsonFeatureCollectionDto> typed = failing.ExportFeatureCollection(document);
            Result<MetadataProperties> metadata = failing.ExportMetadata(document);

            Assert.True(typed.IsFailure);
            Assert.True(metadata.IsFailure);
            Assert.Equal(IwxxmErrorCodes.GeoJsonExportError, typed.Errors[0].Code);
            Assert.Equal(IwxxmErrorCodes.GeoJsonExportError, metadata.Errors[0].Code);
            Assert.Equal(text.Errors[0].Code, typed.Errors[0].Code);
        }

        [Theory]
        [InlineData(MetarPath)]
        [InlineData(BulletinPath)]
        [InlineData("Samples/wmo-examples/WAFS-Example.xml")]
        public void ToMetadata_EqualsTheMetadataOfToGeoJson(string path)
        {
            IwxxmDocument document = IwxxmParser.ParseFile(path).Value;
            var options = GeoJsonSerializerOptions.Create(false);

            GeoJsonFeatureCollectionDto read = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(IwxxmGeoJsonExporter.ToGeoJson(document).Value)!;
            Result<MetadataProperties> metadata = IwxxmGeoJsonExporter.ToMetadata(document);

            Assert.True(metadata.IsSuccess);
            Assert.Equal(JsonSerializer.Serialize(read.Metadata, options), JsonSerializer.Serialize(metadata.Value, options));
        }

        [Fact]
        public void ToMetadata_OfABulletin_CarriesTheBulletinLevelMetadata()
        {
            IwxxmDocument document = IwxxmParser.ParseFile(BulletinPath).Value;

            MetadataProperties metadata = IwxxmGeoJsonExporter.ToMetadata(document).Value;

            Assert.NotNull(metadata.BulletinIdentifier);
            Assert.True(metadata.ReportCount > 0);
        }

        private sealed class ThrowingBuild : Iwxxm.Net.Application.Ports.Out.IGeoJsonExporter
        {
            public string Export(IwxxmDocument document, GeoJsonExportOptions options) =>
                throw new InvalidOperationException("Simulated exporter failure.");

            public GeoJsonFeatureCollectionDto Build(IwxxmDocument document, GeoJsonExportOptions? options) =>
                throw new InvalidOperationException("Simulated exporter failure.");
        }
    }
}
