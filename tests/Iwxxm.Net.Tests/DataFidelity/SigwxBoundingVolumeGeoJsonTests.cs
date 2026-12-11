using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests.DataFidelity
{
    /// <summary>
    /// The vertical bounds of a SIGWX chart (<c>boundingVolume/ElevatedEnvelope</c>) are exported in the GeoJSON root
    /// <c>metadata</c>, so a consumer can tell SWH (FL250-600) from SWM (FL100-450) charts, including charts without
    /// any feature (NO DATA). Keys are those of every vertical limit of the export, prefixed by <c>lowerElevation</c> / <c>upperElevation</c>.
    /// </summary>
    public sealed class SigwxBoundingVolumeGeoJsonTests
    {
        private const string WafsPath = "Samples/wmo-examples/WAFS-Example.xml";
        private const string CompactPath = "Samples/sigwx-swh-2025-2.xml";
        private const string MetOfficePath = "Samples/external/metoffice/example-iwxxm-2025-2-sigwx-non-operational.xml";

        private static JsonDocument Export(IwxxmDocument document) =>
            JsonDocument.Parse(IwxxmGeoJsonExporter.ToGeoJson(document).Value);

        [Fact]
        public void Wafs_Metadata_CarriesTheElevatedEnvelopeBounds()
        {
            using (JsonDocument json = JsonDocument.Parse(IwxxmParser.ParseFileToGeoJson(WafsPath).Value))
            {
                JsonElement metadata = json.RootElement.GetProperty("metadata");
                Assert.Equal(100, metadata.GetProperty("lowerElevation").GetDouble());
                Assert.Equal("FL", metadata.GetProperty("lowerElevationUom").GetString());
                Assert.Equal("STD", metadata.GetProperty("lowerElevationReference").GetString());
                Assert.Equal(600, metadata.GetProperty("upperElevation").GetDouble());
                Assert.Equal("FL", metadata.GetProperty("upperElevationUom").GetString());
                Assert.Equal("STD", metadata.GetProperty("upperElevationReference").GetString());
            }
        }

        [Fact]
        public void Compact_Metadata_CarriesTheLimits_WithoutAnInventedReference()
        {
            using (JsonDocument json = JsonDocument.Parse(IwxxmParser.ParseFileToGeoJson(CompactPath).Value))
            {
                JsonElement metadata = json.RootElement.GetProperty("metadata");
                Assert.Equal(250, metadata.GetProperty("lowerElevation").GetDouble());
                Assert.Equal(630, metadata.GetProperty("upperElevation").GetDouble());
                Assert.Equal("FL", metadata.GetProperty("upperElevationUom").GetString());
                Assert.False(metadata.TryGetProperty("lowerElevationReference", out _));
            }
        }

        [Fact]
        public void NoDataChart_WithoutFeatures_StillCarriesTheBounds()
        {
            // The schema requires a feature, so the chart without any (the Domain allows it) is built from the sample's own values.
            Sigwx sample = IwxxmParser.ParseFileAs<Sigwx>(WafsPath).Value;
            Result<Sigwx> parsed = Sigwx.Create(
                sample.Id, sample.IssuingCentre, sample.ReportStatus, sample.PermissibleUsage, sample.IssueTimeUtc,
                sample.ValidFromUtc, sample.ValidUntilUtc, sample.LowerLimit, sample.UpperLimit);
            Assert.True(parsed.IsSuccess, string.Join(" | ", parsed.Errors.Take(3)));

            using (JsonDocument json = Export(parsed.Value))
            {
                Assert.Equal(0, json.RootElement.GetProperty("features").GetArrayLength());
                JsonElement metadata = json.RootElement.GetProperty("metadata");
                Assert.Equal(100, metadata.GetProperty("lowerElevation").GetDouble());
                Assert.Equal(600, metadata.GetProperty("upperElevation").GetDouble());
            }
        }

        [Fact]
        public void Bulletin_SummarisesEachSigwxChart_WithItsOwnBounds()
        {
            MeteorologicalBulletin bulletin = IwxxmParser.ParseBulletinFile(MetOfficePath).Value;
            Sigwx[] charts = bulletin.Reports.OfType<Sigwx>().ToArray();
            Assert.NotEmpty(charts);

            using (JsonDocument json = Export(bulletin))
            {
                JsonElement metadata = json.RootElement.GetProperty("metadata");
                Assert.False(metadata.TryGetProperty("lowerElevation", out _));
                JsonElement[] summaries = metadata.GetProperty("sigwxReports").EnumerateArray().ToArray();
                Assert.Equal(charts.Length, summaries.Length);
                for (int i = 0; i < charts.Length; i++)
                {
                    Assert.Equal(charts[i].Id, summaries[i].GetProperty("id").GetString());
                    Assert.Equal(charts[i].LowerLimit.Amount, summaries[i].GetProperty("lowerElevation").GetDouble());
                    Assert.Equal(charts[i].UpperLimit.Amount, summaries[i].GetProperty("upperElevation").GetDouble());
                    Assert.Equal("FL", summaries[i].GetProperty("upperElevationUom").GetString());
                }
            }
        }

        private static Sigwx ChartWith(VerticalLimit lower, VerticalLimit upper)
        {
            Sigwx sample = IwxxmParser.ParseFileAs<Sigwx>(WafsPath).Value;
            Result<Sigwx> chart = Sigwx.Create(
                sample.Id, sample.IssuingCentre, sample.ReportStatus, sample.PermissibleUsage, sample.IssueTimeUtc,
                sample.ValidFromUtc, sample.ValidUntilUtc, lower, upper);
            Assert.True(chart.IsSuccess, string.Join(" | ", chart.Errors.Take(3)));
            return chart.Value;
        }

        private static JsonElement MetadataOf(JsonDocument json) => json.RootElement.GetProperty("metadata");

        [Fact]
        public void SpecialValueAndNilBounds_AreExportedWithoutANumber()
        {
            var inapplicable = new CodeListValue<NilReason>(NilReason.Inapplicable, "inapplicable");
            Sigwx chart = ChartWith(
                VerticalLimit.FromSpecialValue(VerticalSpecialValue.Ground, VerticalReference.Sfc),
                VerticalLimit.Nil(inapplicable));

            using (JsonDocument json = Export(chart))
            {
                JsonElement metadata = MetadataOf(json);
                Assert.Equal("GND", metadata.GetProperty("lowerElevationSpecialValue").GetString());
                Assert.Equal("SFC", metadata.GetProperty("lowerElevationReference").GetString());
                Assert.False(metadata.TryGetProperty("lowerElevation", out _));
                Assert.False(metadata.TryGetProperty("lowerElevationNilReason", out _));

                Assert.Contains("inapplicable", metadata.GetProperty("upperElevationNilReason").GetString());
                Assert.False(metadata.TryGetProperty("upperElevation", out _));
                Assert.False(metadata.TryGetProperty("upperElevationSpecialValue", out _));
                Assert.False(metadata.TryGetProperty("upperElevationFlightLevel", out _));
            }
        }

        [Fact]
        public void NonStdReferenceOrNonFlightLevelUnit_KeepsTheReportedValue_AndDerivesNoFlightLevel()
        {
            // 3000 M above MSL, and FL250 against MSL (not a pressure altitude): neither is a flight level.
            Sigwx chart = ChartWith(
                VerticalLimit.Create(3000, VerticalUnit.Meters, VerticalReference.Msl).Value,
                VerticalLimit.Create(250, VerticalUnit.FlightLevel, VerticalReference.Msl).Value);

            using (JsonDocument json = Export(chart))
            {
                JsonElement metadata = MetadataOf(json);
                Assert.Equal(3000, metadata.GetProperty("lowerElevation").GetDouble());
                Assert.Equal("M", metadata.GetProperty("lowerElevationUom").GetString());
                Assert.Equal("MSL", metadata.GetProperty("lowerElevationReference").GetString());
                Assert.Equal(250, metadata.GetProperty("upperElevation").GetDouble());
                Assert.Equal("FL", metadata.GetProperty("upperElevationUom").GetString());
                Assert.Equal("MSL", metadata.GetProperty("upperElevationReference").GetString());
                Assert.False(metadata.TryGetProperty("lowerElevationFlightLevel", out _));
                Assert.False(metadata.TryGetProperty("upperElevationFlightLevel", out _));
            }
        }

        private static MeteorologicalBulletin BulletinOf(params IwxxmReport[] members)
        {
            var results = new List<Result<IwxxmReport>>();
            foreach (IwxxmReport member in members)
                results.Add(Result<IwxxmReport>.Success(member));
            Result<MeteorologicalBulletin> bulletin = MeteorologicalBulletin.Create("b1", "A_LTXX01YUDD010000_C_YUDD_20260301000000", results);
            Assert.True(bulletin.IsSuccess, string.Join(" | ", bulletin.Errors.Take(3)));
            return bulletin.Value;
        }

        [Fact]
        public void Bulletin_MixingSigwxAndOtherReports_SummarisesOnlyTheSigwxCharts()
        {
            Metar metar = IwxxmParser.ParseFileAs<Metar>("Samples/wmo-examples/metar-A3-1.xml").Value;
            Sigwx first = IwxxmParser.ParseFileAs<Sigwx>(WafsPath).Value;
            Sigwx second = IwxxmParser.ParseFileAs<Sigwx>(CompactPath).Value;

            using (JsonDocument json = Export(BulletinOf(metar, first, second)))
            {
                JsonElement metadata = MetadataOf(json);
                Assert.Equal(3, metadata.GetProperty("reportCount").GetInt32());
                Assert.False(metadata.TryGetProperty("lowerElevation", out _));
                JsonElement[] summaries = metadata.GetProperty("sigwxReports").EnumerateArray().ToArray();
                Assert.Equal(2, summaries.Length);
                Assert.Equal(first.Id, summaries[0].GetProperty("id").GetString());
                Assert.Equal(100, summaries[0].GetProperty("lowerElevation").GetDouble());
                Assert.Equal(second.Id, summaries[1].GetProperty("id").GetString());
                Assert.Equal(250, summaries[1].GetProperty("lowerElevation").GetDouble());
                Assert.DoesNotContain(summaries, s => s.GetProperty("id").GetString() == metar.Id);
            }
        }

        [Fact]
        public void Bulletin_WithoutSigwx_HasNoSigwxReportsKey()
        {
            Metar metar = IwxxmParser.ParseFileAs<Metar>("Samples/wmo-examples/metar-A3-1.xml").Value;

            using (JsonDocument json = Export(BulletinOf(metar)))
            {
                JsonElement metadata = MetadataOf(json);
                Assert.Equal(1, metadata.GetProperty("reportCount").GetInt32());
                Assert.False(metadata.TryGetProperty("sigwxReports", out _));
                Assert.False(metadata.TryGetProperty("lowerElevation", out _));
            }
        }

        [Fact]
        public void NonSigwxDocument_HasNoElevationKeys()
        {
            const string metar = "Samples/wmo-examples/metar-A3-1.xml";
            using (JsonDocument json = JsonDocument.Parse(IwxxmParser.ParseFileToGeoJson(metar).Value))
            {
                JsonElement metadata = json.RootElement.GetProperty("metadata");
                Assert.False(metadata.TryGetProperty("lowerElevation", out _));
                Assert.False(metadata.TryGetProperty("sigwxReports", out _));
            }
        }
    }
}
