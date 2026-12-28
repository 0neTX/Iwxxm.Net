using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Iwxxm.Net.Export.GeoPackage.Model;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Export.GeoPackage.Tests
{
    /// <summary>
    /// The GeoPackage package must see exactly the features the GeoJSON exporter writes: same count, ids, property keys
    /// and values, in the same order.
    /// </summary>
    public sealed class GeoPackageFeatureSourceTests
    {
        public static IEnumerable<object[]> Samples() => SampleFiles.All();

        private static IwxxmDocument Parse(string sample)
        {
            var result = IwxxmParser.ParseFile(SampleFiles.PathOf(sample));
            Assert.True(result.IsSuccess, string.Join(" | ", result.Errors));
            return result.Value;
        }

        private static JsonDocument GeoJsonOf(IwxxmDocument document)
        {
            var result = IwxxmGeoJsonExporter.ToGeoJson(document);
            Assert.True(result.IsSuccess, string.Join(" | ", result.Errors));
            return JsonDocument.Parse(result.Value);
        }

        [Fact]
        public void Samples_IncludeTheBulletinAndTheSigwxExamples()
        {
            var names = SampleFiles.All().Select(a => (string)a[0]).ToList();
            Assert.Contains("metar-NIL-collect.xml", names);
            Assert.Contains("WAFS-Example.xml", names);
            Assert.Equal(29, names.Count);
        }

        [Theory]
        [MemberData(nameof(Samples))]
        public void Features_AreTheOnesOfTheGeoJsonExporter(string sample)
        {
            IwxxmDocument document = Parse(sample);
            GeoPackageDocumentModel model = GeoPackageFeatureSource.Read(document);
            using JsonDocument geoJson = GeoJsonOf(document);
            List<JsonElement> expected = geoJson.RootElement.GetProperty("features").EnumerateArray().ToList();

            Assert.Equal(expected.Count, model.Features.Count);
            for (int i = 0; i < expected.Count; i++)
            {
                JsonElement feature = expected[i];
                GeoPackageFeature actual = model.Features[i];
                string where = sample + " feature " + i;

                string? expectedId = feature.TryGetProperty("id", out JsonElement id) ? id.GetString() : null;
                Assert.True(expectedId == actual.FeatureId, where + ": id");

                JsonProperty[] expectedProperties = feature.GetProperty("properties").EnumerateObject().ToArray();
                // The properties column is the properties member of the GeoJSON feature: same members, same values.
                using JsonDocument written = JsonDocument.Parse(GeoPackagePropertiesJson.Write(actual));
                JsonProperty[] writtenProperties = written.RootElement.EnumerateObject().ToArray();
                Assert.Equal(expectedProperties.Select(p => p.Name), writtenProperties.Select(p => p.Name));
                for (int p = 0; p < expectedProperties.Length; p++)
                    Assert.True(JsonSerializer.Serialize(expectedProperties[p].Value, Compact) == JsonSerializer.Serialize(writtenProperties[p].Value, Compact), where + " / " + expectedProperties[p].Name);

                AssertColumn(expectedProperties, "featureType", actual.FeatureType, where);
                AssertColumn(expectedProperties, "reportId", actual.ReportId, where);
                AssertColumn(expectedProperties, "reportType", actual.ReportType, where);
                AssertColumn(expectedProperties, "bulletinIdentifier", actual.BulletinIdentifier, where);
                AssertColumn(expectedProperties, "issueTimeUtc", actual.IssueTime?.ToString("O", System.Globalization.CultureInfo.InvariantCulture), where);
            }
        }

        [Theory]
        [MemberData(nameof(Samples))]
        public void DocumentInformation_MatchesTheGeoJsonMetadata(string sample)
        {
            IwxxmDocument document = Parse(sample);
            GeoPackageDocumentModel model = GeoPackageFeatureSource.Read(document);
            using JsonDocument geoJson = GeoJsonOf(document);
            JsonElement metadata = geoJson.RootElement.GetProperty("metadata");

            Assert.Equal(metadata.GetProperty("id").GetString(), model.DocumentId);
            Assert.Equal(metadata.GetProperty("reportType").GetString(), model.DocumentType.ToString());
            string? bulletinId = metadata.TryGetProperty("bulletinIdentifier", out JsonElement b) ? b.GetString() : null;
            Assert.Equal(bulletinId, model.BulletinIdentifier);

            if (document is MeteorologicalBulletin bulletin)
            {
                Assert.Equal(bulletin.Reports.Count, model.Reports.Count);
                Assert.Equal(metadata.GetProperty("reportCount").GetInt32(), model.Reports.Count);
                Assert.All(model.Reports, r => Assert.Equal(bulletin.BulletinIdentifier, r.BulletinIdentifier));
            }
            else
            {
                GeoPackageReportRecord record = Assert.Single(model.Reports);
                Assert.Equal(document.Id, record.ReportId);
                Assert.Null(record.BulletinIdentifier);
                Assert.Equal(metadata.GetProperty("reportStatus").GetString(), record.ReportStatus);
                Assert.Equal(metadata.GetProperty("permissibleUsage").GetString(), record.PermissibleUsage);
                Assert.Equal(metadata.TryGetProperty("permissibleUsageReason", out JsonElement reason) ? reason.GetString() : null, record.PermissibleUsageReason);
                Assert.Equal(metadata.TryGetProperty("permissibleUsageSupplementary", out JsonElement supplementary) ? supplementary.GetString() : null, record.PermissibleUsageSupplementary);
                Assert.True(SameText(metadata.GetProperty("issueTimeUtc").GetString(), record.IssueTime.ToString("O", System.Globalization.CultureInfo.InvariantCulture)));
            }

            // Every feature belongs to one of the reports of the document.
            Assert.All(model.Features, f => Assert.Contains(model.Reports, r => r.ReportId == f.ReportId));
        }

        [Fact]
        public void Bulletin_FeaturesCarryTheBulletinIdentifier()
        {
            IwxxmDocument document = Parse("metar-NIL-collect.xml");
            var bulletin = Assert.IsType<MeteorologicalBulletin>(document);
            GeoPackageDocumentModel model = GeoPackageFeatureSource.Read(document);

            Assert.NotEmpty(model.Features);
            Assert.Equal(bulletin.BulletinIdentifier, model.BulletinIdentifier);
            Assert.All(model.Features, f => Assert.Equal(bulletin.BulletinIdentifier, f.BulletinIdentifier));
            Assert.All(model.Reports, r => Assert.Equal(bulletin.BulletinIdentifier, r.BulletinIdentifier));
        }

        [Fact]
        public void StandaloneReport_FeaturesHaveNoBulletinIdentifier()
        {
            GeoPackageDocumentModel model = GeoPackageFeatureSource.Read(Parse("metar-A3-1.xml"));

            Assert.NotEmpty(model.Features);
            Assert.Null(model.BulletinIdentifier);
            Assert.All(model.Features, f => Assert.Null(f.BulletinIdentifier));
            Assert.All(model.Features, f => Assert.Equal("METAR_OBSERVATION", f.FeatureType));
        }

        [Fact]
        public void SigwxExample_ProducesManyFeaturesOfSeveralTypes()
        {
            GeoPackageDocumentModel model = GeoPackageFeatureSource.Read(Parse("WAFS-Example.xml"));

            Assert.True(model.Features.Count > 1);
            Assert.True(model.Features.Select(f => f.FeatureType).Distinct().Count() > 1);
            Assert.All(model.Features, f => Assert.NotNull(f.FeatureType));
        }

        [Fact]
        public void Read_NullDocument_Throws() =>
            Assert.Throws<ArgumentNullException>(() => GeoPackageFeatureSource.Read(null!));

        private static void AssertColumn(JsonProperty[] expectedProperties, string key, string? actual, string where)
        {
            string? expected = expectedProperties.Where(p => p.Name == key).Select(p => p.Value.GetString()).FirstOrDefault();
            Assert.True(SameText(expected, actual), where + ": column " + key + " expected '" + expected + "' but was '" + actual + "'");
        }

        private static readonly System.Text.RegularExpressions.Regex IsoInstant =
            new System.Text.RegularExpressions.Regex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

        /// <summary>
        /// Equal text, or two ISO 8601 instants that denote the same moment. The GeoJSON writer and the table columns
        /// format the same instant with different fraction digits, so the instant is what must agree.
        /// </summary>
        private static bool SameText(string? expected, string? actual)
        {
            if (expected == actual)
                return true;
            if (expected == null || actual == null || !IsoInstant.IsMatch(expected) || !IsoInstant.IsMatch(actual))
                return false;
            return DateTimeOffset.TryParse(expected, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind, out DateTimeOffset e)
                && DateTimeOffset.TryParse(actual, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind, out DateTimeOffset a)
                && e == a;
        }

        private static readonly JsonSerializerOptions Compact = GeoJsonSerializerOptions.Create();
    }
}
