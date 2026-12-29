using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Iwxxm.Net.Reports;
using Xunit;

namespace Iwxxm.Net.Tests.DataFidelity
{
    /// <summary>
    /// The GeoJSON <c>metadata</c> of a SIGWX chart carries <c>originatingCentre</c> and <c>phenomenonBaseTimeUtc</c>
    /// (root metadata of a single chart and each entry of <c>sigwxReports</c> of a bulletin). Other products have neither key.
    /// </summary>
    public sealed class SigwxOriginatingCentreMetadataTests
    {
        private const string WafsPath = "Samples/wmo-examples/WAFS-Example.xml";
        private const string MetOfficePath = "Samples/external/metoffice/example-iwxxm-2025-2-sigwx-non-operational.xml";
        private const string MetarPath = "Samples/wmo-examples/metar-A3-1.xml";

        private static JsonDocument Export(IwxxmDocument document) =>
            JsonDocument.Parse(IwxxmGeoJsonExporter.ToGeoJson(document).Value);

        private static Sigwx Rebuild(Sigwx sample, DateTimeOffset? baseTime)
        {
            Result<Sigwx> chart = Sigwx.Create(
                sample.Id, sample.IssuingCentre, sample.ReportStatus, sample.PermissibleUsage, sample.IssueTimeUtc,
                sample.ValidFromUtc, sample.ValidUntilUtc, sample.LowerLimit, sample.UpperLimit,
                jetStreams: sample.JetStreams, phenomenonBaseTimeUtc: baseTime);
            Assert.True(chart.IsSuccess, string.Join(" | ", chart.Errors.Take(3)));
            return chart.Value;
        }

        [Fact]
        public void Wafs_Mapper_ReadsThePhenomenonBaseTime()
        {
            Sigwx chart = IwxxmParser.ParseFileAs<Sigwx>(WafsPath).Value;
            Assert.Equal(new DateTimeOffset(2001, 1, 30, 18, 0, 0, TimeSpan.Zero), chart.PhenomenonBaseTimeUtc);
        }

        [Fact]
        public void SingleChart_Metadata_CarriesTheCentreAndTheBaseTime()
        {
            using (JsonDocument json = JsonDocument.Parse(IwxxmParser.ParseFileToGeoJson(WafsPath).Value))
            {
                JsonElement metadata = json.RootElement.GetProperty("metadata");
                Assert.Equal("London", metadata.GetProperty("originatingCentre").GetString());
                Assert.Equal("2001-01-30T18:00:00+00:00", metadata.GetProperty("phenomenonBaseTimeUtc").GetString());
            }
        }

        [Fact]
        public void Bulletin_SummarisesTheCentreAndTheBaseTimeOfEachChart()
        {
            MeteorologicalBulletin bulletin = IwxxmParser.ParseBulletinFile(MetOfficePath).Value;
            Sigwx[] charts = bulletin.Reports.OfType<Sigwx>().ToArray();
            Assert.True(charts.Length > 1);

            using (JsonDocument json = Export(bulletin))
            {
                JsonElement metadata = json.RootElement.GetProperty("metadata");
                Assert.False(metadata.TryGetProperty("originatingCentre", out _));
                Assert.False(metadata.TryGetProperty("phenomenonBaseTimeUtc", out _));
                JsonElement[] summaries = metadata.GetProperty("sigwxReports").EnumerateArray().ToArray();
                Assert.Equal(charts.Length, summaries.Length);
                for (int i = 0; i < charts.Length; i++)
                {
                    Assert.Equal(charts[i].IssuingCentre, summaries[i].GetProperty("originatingCentre").GetString());
                    Assert.NotNull(charts[i].PhenomenonBaseTimeUtc);
                    Assert.Equal(
                        charts[i].PhenomenonBaseTimeUtc!.Value,
                        DateTimeOffset.Parse(summaries[i].GetProperty("phenomenonBaseTimeUtc").GetString()!, System.Globalization.CultureInfo.InvariantCulture));
                }
            }
        }

        [Fact]
        public void Bulletin_WithDifferentBaseTimes_KeepsEachChartsOwn()
        {
            Sigwx sample = IwxxmParser.ParseFileAs<Sigwx>(WafsPath).Value;
            DateTimeOffset first = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero);
            Sigwx a = Rebuild(sample, first);
            Sigwx b = Rebuild(sample, null);

            var members = new List<Result<IwxxmReport>> { Result<IwxxmReport>.Success(a), Result<IwxxmReport>.Success(b) };
            MeteorologicalBulletin bulletin = MeteorologicalBulletin.Create("b1", "A_LTXX01YUDD010000_C_YUDD_20260301000000", members).Value;

            using (JsonDocument json = Export(bulletin))
            {
                JsonElement[] summaries = json.RootElement.GetProperty("metadata").GetProperty("sigwxReports").EnumerateArray().ToArray();
                Assert.Equal(2, summaries.Length);
                Assert.Equal("2026-03-01T00:00:00+00:00", summaries[0].GetProperty("phenomenonBaseTimeUtc").GetString());
                Assert.Equal("London", summaries[1].GetProperty("originatingCentre").GetString());
                Assert.False(summaries[1].TryGetProperty("phenomenonBaseTimeUtc", out _));
            }
        }

        [Fact]
        public void SigwxWithoutABaseTime_OmitsOnlyThatKey()
        {
            Sigwx chart = Rebuild(IwxxmParser.ParseFileAs<Sigwx>(WafsPath).Value, null);
            Assert.Null(chart.PhenomenonBaseTimeUtc);

            using (JsonDocument json = Export(chart))
            {
                JsonElement metadata = json.RootElement.GetProperty("metadata");
                Assert.Equal("London", metadata.GetProperty("originatingCentre").GetString());
                Assert.False(metadata.TryGetProperty("phenomenonBaseTimeUtc", out _));
            }
        }

        [Fact]
        public void Sigwx_WithANonUtcBaseTime_IsRejected()
        {
            Sigwx sample = IwxxmParser.ParseFileAs<Sigwx>(WafsPath).Value;
            Result<Sigwx> chart = Sigwx.Create(
                sample.Id, sample.IssuingCentre, sample.ReportStatus, sample.PermissibleUsage, sample.IssueTimeUtc,
                sample.ValidFromUtc, sample.ValidUntilUtc, sample.LowerLimit, sample.UpperLimit,
                phenomenonBaseTimeUtc: new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.FromHours(2)));
            Assert.False(chart.IsSuccess);
        }

        [Fact]
        public void NonSigwxReport_EmitsNeitherKey()
        {
            using (JsonDocument json = JsonDocument.Parse(IwxxmParser.ParseFileToGeoJson(MetarPath).Value))
            {
                JsonElement metadata = json.RootElement.GetProperty("metadata");
                Assert.False(metadata.TryGetProperty("originatingCentre", out _));
                Assert.False(metadata.TryGetProperty("phenomenonBaseTimeUtc", out _));
            }
        }

        [Fact]
        public void Dto_RoundTrips_BothMembers_AtTheRootAndInTheSigwxEntries()
        {
            string text = IwxxmParser.ParseFileToGeoJson(MetOfficePath).Value;
            GeoJsonFeatureCollectionDto read = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(text)!;
            SigwxReportMetadata entry = read.Metadata!.SigwxReports![0];
            Assert.Equal("London", entry.OriginatingCentre);
            Assert.NotNull(entry.PhenomenonBaseTimeUtc);

            string again = JsonSerializer.Serialize(read, GeoJsonSerializerOptions.Create(false));
            Assert.Equal(text, again);

            string single = IwxxmParser.ParseFileToGeoJson(WafsPath).Value;
            GeoJsonFeatureCollectionDto root = JsonSerializer.Deserialize<GeoJsonFeatureCollectionDto>(single)!;
            Assert.Equal("London", root.Metadata!.OriginatingCentre);
            Assert.Equal(new DateTimeOffset(2001, 1, 30, 18, 0, 0, TimeSpan.Zero), root.Metadata.PhenomenonBaseTimeUtc);
            Assert.Equal(single, JsonSerializer.Serialize(root, GeoJsonSerializerOptions.Create(false)));
        }
    }
}
